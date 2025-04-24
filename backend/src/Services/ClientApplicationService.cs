using System.Security.Cryptography.X509Certificates;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Protocols.Configuration;

namespace backend.src.Services
{
	public class ClientApplicationService
	{
		public readonly string[] scopes = ["https://graph.microsoft.com/.default"];

		public IConfidentialClientApplication? app;

		public ClientApplicationService(IConfiguration config)
		{
			if (config["LoginBypass"] != null)
				return; // We will never use this app in bypass mode

			// FIXME: Add custom configuration exception

			// strinfigy config
			// Console.WriteLine("Config:");
			// foreach (var key in config.AsEnumerable())
			// {
			// 	Console.WriteLine($"{key.Key}: {key.Value}");
			// }


			var partialPath =
				config["CertificatePath"] ?? throw new Exception("CertificatePath not specified");
			var certificatePath =
				Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), partialPath)) ?? "";

			var clientId = config["ClientId"] ?? throw new Exception("ClientId not specified");
			var tenantId = config["TenantId"] ?? throw new Exception("TenantId not specified");
			var redirectUri =
				config["RedirectUri"] ?? throw new Exception("RedirectUri not specified");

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
