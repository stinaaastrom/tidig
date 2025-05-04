namespace backend.src.Services
{
	public class ConfigService(IConfiguration config)
	{
		private readonly IConfiguration _config = config;

		public string GetClientId()
		{
			return _config["ClientId"] ?? "";
		}

		public string GetTenantId()
		{
			return _config["TenantId"] ?? "";
		}

		public string GetCertificatePath()
		{
			return Path.GetFullPath(
					Path.Combine(Directory.GetCurrentDirectory(), _config["CertificatePath"] ?? "")
				) ?? "";
		}

		public string GetRedirectUri()
		{
			return _config["RedirectUri"] ?? "";
		}
	}
}
