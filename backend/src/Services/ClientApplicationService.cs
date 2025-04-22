using System.Security.Cryptography.X509Certificates;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Protocols.Configuration;

namespace backend.src.Services
{
	public class ClientApplicationService
	{
		public readonly string[] scopes = ["https://graph.microsoft.com/.default"];

		public IConfidentialClientApplication app;

		public ClientApplicationService(IConfiguration config)
		{
			// FIXME: Add custom configuration exception

			// strinfigy config
			// Console.WriteLine("Config:");
			// foreach (var key in config.AsEnumerable())
			// {
			// 	Console.WriteLine($"{key.Key}: {key.Value}");
			// }
			var partialPath = config["CertificatePath"] ?? throw new Exception();
			var certificatePath =
				Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), partialPath)) ?? "";

			var clientId = config["ClientId"] ?? throw new Exception();
			var tenantId = config["TenantId"] ?? throw new Exception();
			var redirectUri = config["RedirectUri"] ?? throw new Exception();

			var cert = X509CertificateLoader.LoadPkcs12FromFile(certificatePath, "");

			app = ConfidentialClientApplicationBuilder
				.Create(clientId)
				.WithRedirectUri(redirectUri)
				.WithAuthority($"https://login.microsoftonline.com/{tenantId}")
				.WithCertificate(cert)
				.Build();
		}
	}
}
