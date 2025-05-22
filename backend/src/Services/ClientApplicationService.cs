using Microsoft.Identity.Client;

namespace backend.src.Services
{
	public class ClientApplicationService
	{
		public readonly string[] scopes =
		[
			"https://graph.microsoft.com/.default",
			"email",
			"profile",
			"offline_access",
		];

		public IConfidentialClientApplication? app;

		public ClientApplicationService(IConfiguration config)
		{
			if (config["LoginBypass"] != null)
				return; // We will never use this app in bypass mode

			var clientId = config["ClientId"] ?? throw new Exception("ClientId not specified");
			var tenantId = config["TenantId"] ?? throw new Exception("TenantId not specified");
			var redirectUri =
				config["RedirectUri"] ?? throw new Exception("RedirectUri not specified");
			var clientSecret =
				config["ClientSecret"] ?? throw new Exception("ClientSecret not specified");

			app = ConfidentialClientApplicationBuilder
				.Create(clientId)
				.WithRedirectUri(redirectUri)
				.WithAuthority($"https://login.microsoftonline.com/{tenantId}")
				.WithClientSecret(clientSecret)
				.Build();
		}
	}
}
