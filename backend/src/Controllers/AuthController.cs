using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using System.ComponentModel.DataAnnotations;
	using System.Diagnostics.CodeAnalysis;
	using backend.src.Services;
	using Microsoft.EntityFrameworkCore;
	using Models;

	[ApiController]
	[ExcludeFromCodeCoverage]
	public class AuthController(
		TrsDbContext db,
		SessionContext session,
		ClientApplicationService clientApp,
		IConfiguration config
	) : ControllerBase
	{
		/// <remarks>
		/// Generates a SSO-Login URI using LiU Entra ID
		/// </remarks>
		/// <param name="path">The users is redirected to this path after auth</param>
		/// <returns>Returns the SSO-login URI</returns>
		/// <exception cref="Exception"></exception>
		[HttpGet("sso-uri")]
		public async Task<ActionResult<AuthRequest>> GetSSOUri([FromQuery] string path = "/")
		{
			if (config["LoginBypass"] != null)
			{
				return Ok(new AuthRequest { LoginUri = $"/auth?code=bypass&state={path}" });
			}

			if (clientApp.app == null)
			{
				throw new Exception("clientApp is null");
			}

			var res = await clientApp
				.app.GetAuthorizationRequestUrl(clientApp.scopes)
				.WithExtraQueryParameters($"state={path}")
				.ExecuteAsync();

			return Ok(new AuthRequest { LoginUri = res.AbsoluteUri });
		}

		/// <remarks>
		///	Gets the authorization code from after the user after logging in, verifies the code and returns the session id
		/// </remarks>
		/// <param name="code">The OAuth authorization code</param>
		/// <returns>Returns the session token</returns>
		/// <exception cref="Exception"></exception>
		[HttpGet("auth")]
		public async Task<ActionResult<AuthResponse>> CreateSession(
			[Required] [FromQuery] string code
		)
		{
			string accountId;
			string liuId;
			string name;
			string email;
			Role role;
			DateTimeOffset expiresOn;

			bool loginBypass = config["LoginBypass"] != null;

			if (loginBypass)
			{
				liuId = DotNetEnv.Env.GetString("BypassLiuId") ?? "svesv123";
				name = DotNetEnv.Env.GetString("BypassName") ?? "Sven Svensson";
				email = liuId + "@liu.se";
				accountId = liuId;
				if (!Enum.TryParse(DotNetEnv.Env.GetString("BypassRole"), out role))
				{
					role = Role.User;
				}
				expiresOn = DateTimeOffset.UtcNow.AddDays(7);
			}
			else
			{
				if (clientApp.app == null)
				{
					throw new Exception("clientApp is null");
				}

				var res = await clientApp
					.app.AcquireTokenByAuthorizationCode(clientApp.scopes, code)
					.ExecuteAsync();

				bool isAdmin = res.ClaimsPrincipal.Claims.Any(c =>
					c.Type == "roles" && c.Value == "trsAdmin"
				);
				bool isUser = res.ClaimsPrincipal.Claims.Any(c =>
					c.Type == "roles" && c.Value == "trsUser"
				);

				if (isAdmin)
					role = Role.Admin;
				else if (isUser)
					role = Role.User;
				else
					return Unauthorized();

				accountId = res.Account.HomeAccountId.Identifier;
				liuId = res.Account.Username.Split('@')[0];
				email = res.ClaimsPrincipal.Claims.First(c => c.Type == "email").Value;
				name = res.ClaimsPrincipal.Claims.First(c => c.Type == "name").Value;
				expiresOn = res.ExpiresOn;
			}

			User? user = await db
				.Users.Where(user => user.AccountId == accountId)
				.FirstOrDefaultAsync();

			if (user == null)
			{
				user = new User
				{
					LiuId = liuId,
					AccountId = accountId,
					Name = name,
					Email = email,
				};
				await db.Users.AddAsync(user);
			}
			else if (user.Name != name)
			{
				user.Name = name;
			}
			await db.SaveChangesAsync();

			var session = new Session
			{
				UserId = user.Id,
				Role = role,
				ExpiresOn = expiresOn,
			};

			await db.Sessions.AddAsync(session);
			await db.SaveChangesAsync();

			if (loginBypass)
				Response.Cookies.Append("session_id", session.Id.ToString());

			return Ok(new AuthResponse { SessionId = session.Id });
		}

		/// <remarks>
		///	Gets the session data of the current user
		/// </remarks>
		/// <returns>Returns session data</returns>
		[HttpGet("session")]
		public async Task<ActionResult<SessionData>> GetSession()
		{
			var user = await db.Users.Where(u => u.Id == session.UserId).FirstOrDefaultAsync();

			if (user == null)
				return BadRequest("Failed to get user");

			return Ok(new SessionData { Role = session.Role, User = user.ToUserView() });
		}
	}
}
