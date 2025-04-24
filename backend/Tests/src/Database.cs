using backend.src.Models;
using Microsoft.EntityFrameworkCore;

public class TrsDb : IDisposable
{
	public TrsDbContext Context { get; }

	public TrsDb()
	{
		var options = new DbContextOptionsBuilder<TrsDbContext>()
			.UseSqlite("Data Source=:memory:")
			.Options;
		Context = new TrsDbContext(options);
		Context.Database.OpenConnection();
		Context.Database.EnsureCreated();
	}

	public void Dispose()
	{
		if (Context != null)
		{
			Context.Database.CloseConnection();
			Context.Dispose();
		}
	}
}
