using Microsoft.AspNetCore.Mvc;
using Microsoft.Graph;

namespace backend.src.Controllers
{
	using System.ComponentModel.DataAnnotations;
	using System.Security.Cryptography.X509Certificates;
	using backend.src.Services;
	using Microsoft.EntityFrameworkCore;
	using Microsoft.Identity.Client;
	using Microsoft.OpenApi.Extensions;
	using Models;

	[ApiController]
	public class AuthController(
		TrsDbContext db,
		SessionContext session,
		ClientApplicationService clientApp
	) : ControllerBase
	{
		[HttpGet("sso-uri")]
		public async Task<ActionResult<AuthRequest>> GetSSOUri([FromQuery] string path = "/")
		{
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
			var res = await clientApp
				.app.AcquireTokenByAuthorizationCode(clientApp.scopes, code)
				.ExecuteAsync();

			foreach (var claim in res.ClaimsPrincipal.Claims)
			{
				Console.WriteLine($"{claim}");
			}

			bool isAdmin = res.ClaimsPrincipal.Claims.Any(c =>
				c.Type == "roles" && c.Value == "trsAdmin"
			);
			bool isUser = res.ClaimsPrincipal.Claims.Any(c =>
				c.Type == "roles" && c.Value == "trsAdmin"
			);

			Role role;

			if (isAdmin)
				role = Role.Admin;
			else if (isUser)
				role = Role.User;
			else
				return Unauthorized();

			// var name = res.ClaimsPrincipal.Claims.FirstOrDefault(c => c.Type == "name");

			var accountId = res.Account.HomeAccountId.Identifier;
			Console.WriteLine(res.Account.HomeAccountId);
			Console.WriteLine(res.Account.HomeAccountId.Identifier);

			Guid userId = await db
				.User.Where(user => user.AccountId == accountId)
				.Select(user => user.Id)
				.FirstOrDefaultAsync();

			if (userId == Guid.Empty)
			{
				var newUser = new User
				{
					LiuId = res.Account.Username.Split('@')[0],
					AccountId = accountId,
				};
				await db.User.AddAsync(newUser);
				await db.SaveChangesAsync();
				userId = newUser.Id;
			}

			var session = new Session
			{
				UserId = userId,
				Role = role,
				ExpiresOn = res.ExpiresOn,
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
			return Ok(
				new SessionData { LiuId = session.LiuId, Role = session.Role.GetDisplayName() }
			);
		}
	}
}
