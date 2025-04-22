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
		ConfigService configService
	) : ControllerBase
	{
		[HttpGet("sso")]
		public async Task<ActionResult> SSO()
		{
			try
			{
				var cert = X509CertificateLoader.LoadPkcs12FromFile(
					configService.GetCertificatePath(),
					""
				);

				var app = ConfidentialClientApplicationBuilder
					.Create(configService.GetClientId())
					.WithRedirectUri(configService.GetRedirectUri())
					.WithAuthority(
						$"https://login.microsoftonline.com/{configService.GetTenantId()}"
					)
					.WithCertificate(cert)
					.Build();

				var scopes = new List<string> { "https://graph.microsoft.com/.default" };

				var res = await app.GetAuthorizationRequestUrl(scopes).ExecuteAsync();
				Console.WriteLine(res.AbsoluteUri);
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Failed to load certificate: {ex.Message}");
				return BadRequest();
			}
			await db.User.FirstAsync();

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
