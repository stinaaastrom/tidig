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
		public async Task<ActionResult<AuthRequest>> GetSSOUri()
		{
			var res = await clientApp
				.app.GetAuthorizationRequestUrl(clientApp.scopes)
				.ExecuteAsync();

			return Ok(new AuthRequest { LoginUri = res.AbsoluteUri });
		}

		[HttpGet("auth")]
		public async Task<ActionResult> CreateSession([Required] [FromQuery] string code)
		{
			var res = await clientApp
				.app.AcquireTokenByAuthorizationCode(clientApp.scopes, code)
				.ExecuteAsync();

			var groupClaims = res.ClaimsPrincipal.FindAll("groups");
			foreach (var groupClaim in groupClaims)
			{
				string groupId = groupClaim.Value;
				Console.WriteLine($"User is a member of group: {groupId}");
			}

			var claim = res.ClaimsPrincipal.Claims.Where(c => c.Type == "name").First();

			// Hämta/Skapa användare
			// - Lägg till fält AccountId
			// Skapa session i db
			// - Hacka in liuid från innan @ i mejl
			// Skicka session till frontend

			// Guid userId = await db
			// 	.User.Where(user => user.LiuId == liuid)
			// 	.Select(user => user.Id)
			// 	.FirstOrDefaultAsync();

			// if (userId == Guid.Empty)
			// {
			// 	var newUser = new User { LiuId = liuid };
			// 	await db.User.AddAsync(newUser);
			// 	await db.SaveChangesAsync();
			// 	userId = newUser.Id;
			// }

			// var session = await db.Session.AddAsync(new Session { UserId = userId, Role = role });
			// await db.SaveChangesAsync();

			return Ok();
		}

		[HttpGet("login")]
		public async Task<ActionResult<AuthResponse>> Login(
			[Required] [FromQuery] string liuid,
			[FromQuery] Role role
		)
		{
			Guid userId = await db
				.User.Where(user => user.LiuId == liuid)
				.Select(user => user.Id)
				.FirstOrDefaultAsync();

			if (userId == Guid.Empty)
			{
				var newUser = new User { LiuId = liuid };
				await db.User.AddAsync(newUser);
				await db.SaveChangesAsync();
				userId = newUser.Id;
			}

			var session = await db.Session.AddAsync(new Session { UserId = userId, Role = role });
			await db.SaveChangesAsync();

			return Ok(new AuthResponse { SessionId = session.Entity.Id });
		}

		[HttpGet("session")]
		public ActionResult<SessionData> GetSession()
		{
			return Ok(
				new SessionData { LiuId = session.LiuId, Role = session.Role.GetDisplayName() }
			);
		}
	}
}
