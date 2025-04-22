using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
	using System.ComponentModel.DataAnnotations;
	using System.Security.Cryptography.X509Certificates;
	using backend.src.Services;
	using Microsoft.EntityFrameworkCore;
	using Microsoft.Identity.Client;
	using Microsoft.OpenApi.Extensions;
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
		public required string Role { get; set; }
	}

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
		public async Task<ActionResult> Auth([FromQuery] string code)
		{
			var res = await clientApp
				.app.AcquireTokenByAuthorizationCode(clientApp.scopes, code)
				.ExecuteAsync();

			var accessToken = res.AccessToken;

			return Ok();
		}

		[HttpGet("login")]
		public async Task<ActionResult<LoginData>> Login(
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

			return Ok(new LoginData { SessionId = session.Entity.Id });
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
