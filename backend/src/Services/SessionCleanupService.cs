namespace backend.src.Services;

public class SessionCleanupService(IServiceProvider serviceProvider) : BackgroundService
{
	private readonly IServiceProvider _serviceProvider = serviceProvider;

	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		while (!stoppingToken.IsCancellationRequested)
		{
			var now = DateTime.Now;
			var nextSunday = now.AddDays(((int)DayOfWeek.Wednesday - (int)now.DayOfWeek + 7) % 7);
			var nextRunTime = new DateTime(
				nextSunday.Year,
				nextSunday.Month,
				nextSunday.Day,
				17,
				1,
				0
			);

			await Task.Delay(nextRunTime - now, stoppingToken);
			Console.WriteLine($"Session cleanup started at {DateTime.UtcNow}");

			try
			{
				using var scope = _serviceProvider.CreateScope();
				var db = scope.ServiceProvider.GetRequiredService<Models.TrsDbContext>();

				var expiredSessions = db
					.Session.Where(s => s.ExpiresOn <= DateTimeOffset.Now)
					.AsEnumerable();

				db.Session.RemoveRange(expiredSessions);

				await db.SaveChangesAsync(stoppingToken);
			}
			catch (Exception ex)
			{
				Console.Error.WriteLine($"Session cleanup error: {ex.Message}");
			}
		}
	}
}
