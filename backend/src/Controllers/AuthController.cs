using Microsoft.AspNetCore.Mvc;
using Microsoft.Graph;

namespace backend.src.Controllers
{
	using System.ComponentModel.DataAnnotations;
	using backend.src.Services;
	using Microsoft.EntityFrameworkCore;
	using Models;

	public class LoginData
	{
		[Required]
		public required Guid SessionId { get; set; }
	}

	public class SessionData
	{
		[Required]
		public required string LiuId { get; set; }

		[Required]
		public required Role Role { get; set; }
	}

	[ApiController]
	public class AuthController(
		TrsDbContext db,
		SessionContext session,
		ClientApplicationService clientApp,
		IConfiguration config
	) : ControllerBase
	{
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

		[HttpGet("auth")]
		public async Task<ActionResult<AuthResponse>> CreateSession(
			[Required] [FromQuery] string code
		)
		{
			string accountId;
			string liuId;
			Role role;
			DateTimeOffset expiresOn;

			if (config["LoginBypass"] != null)
			{
				liuId = DotNetEnv.Env.GetString("BypassLiuId") ?? "fakeuser";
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

				// foreach (var claim in res.ClaimsPrincipal.Claims)
				// {
				// 	Console.WriteLine($"{claim}");
				// }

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
				expiresOn = res.ExpiresOn;
			}

			Guid userId = await db
				.User.Where(user => user.AccountId == accountId)
				.Select(user => user.Id)
				.FirstOrDefaultAsync();

			if (userId == Guid.Empty)
			{
				var newUser = new User { LiuId = liuId, AccountId = accountId };
				await db.User.AddAsync(newUser);
				await db.SaveChangesAsync();
				userId = newUser.Id;
			}

			var session = new Session
			{
				UserId = userId,
				Role = role,
				ExpiresOn = expiresOn,
			};
			await db.Session.AddAsync(session);
			await db.SaveChangesAsync();

			return Ok(new AuthResponse { SessionId = session.Id });
		}

		// [HttpGet("login")]
		// public async Task<ActionResult<AuthResponse>> Login(
		// 	[Required] [FromQuery] string liuid,
		// 	[FromQuery] Role role
		// )
		// {
		// 	Guid userId = await db
		// 		.User.Where(user => user.LiuId == liuid)
		// 		.Select(user => user.Id)
		// 		.FirstOrDefaultAsync();

		// 	if (userId == Guid.Empty)
		// 	{
		// 		var newUser = new User { LiuId = liuid };
		// 		await db.User.AddAsync(newUser);
		// 		await db.SaveChangesAsync();
		// 		userId = newUser.Id;
		// 	}

		// 	var session = await db.Session.AddAsync(new Session { UserId = userId, Role = role });
		// 	await db.SaveChangesAsync();

		// 	return Ok(new AuthResponse { SessionId = session.Entity.Id });
		// }

		[HttpGet("session")]
		public ActionResult<SessionData> GetSession()
		{
			return Ok(new SessionData { LiuId = session.LiuId, Role = session.Role });
		}
	}
}
