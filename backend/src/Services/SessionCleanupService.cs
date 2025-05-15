using Microsoft.EntityFrameworkCore;

namespace backend.src.Services;

public class SessionCleanupService(IServiceProvider serviceProvider) : BackgroundService
{
	private readonly IServiceProvider _serviceProvider = serviceProvider;

	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		while (!stoppingToken.IsCancellationRequested)
		{
			var now = DateTime.Now;
			var tomorrow = now.AddDays(1);
			var nextRunTime = new DateTime(tomorrow.Year, tomorrow.Month, tomorrow.Day, 3, 0, 0);

			await Task.Delay(tomorrow - now, stoppingToken);
			Console.WriteLine($"Session cleanup started at {DateTime.UtcNow}");

			try
			{
				using var scope = _serviceProvider.CreateScope();
				var db = scope.ServiceProvider.GetRequiredService<Models.TrsDbContext>();

				// TODO: Hack because dates are stored as strings in sqlite, should only select expired sessions.
				var allSessions = await db.Sessions.ToListAsync(cancellationToken: stoppingToken);
				var expiredSessions = allSessions.Where(s => s.ExpiresOn <= DateTimeOffset.Now);
				db.Sessions.RemoveRange(expiredSessions);

				await db.SaveChangesAsync(stoppingToken);
			}
			catch (Exception ex)
			{
				Console.Error.WriteLine($"Session cleanup error: {ex.Message}");
			}
		}
	}
}
