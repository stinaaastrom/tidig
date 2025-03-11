using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using backend.src;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Add CORS policy
builder.Services.AddCors(options =>
{
	options.AddPolicy(
		"AllowAnyOrigin",
		policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()
	);
});

// Add Entity Framework Core using EFCore.InMemory.
builder.Services.AddDbContext<LogsDbContext>(options =>
	// options.UseInMemoryDatabase("InMemoryDb"));
	options.UseSqlite("Data Source=data/logs.db")
);

var app = builder.Build();

app.UseCors("AllowAnyOrigin");

app.UseRouting();

app.wfijiesjgies();

/*
Command for returning all logged data.
Usage when backend is running:
	- Replace ZZZZ with the port on which server is running.
	- Replace XXXX with whatever value you wan to post in the log.
$ curl -X POST http://localhost:ZZZZ/log -H "Content-Type: application/json" -d '{"value": XXXX}'
*/
// app.MapPost(
// 	"/log",
// 	async ([FromBody] Log2 body, LogsDbContext db) =>
// 	{
// 		db.Logs.Add(new Log { Value = body.Value });
// 		await db.SaveChangesAsync();
// 		// print to stdout too
// 		Console.WriteLine($"Logged value: {body.Value}");
// 		return Results.Ok();
// 	}
// );



/*
Command for returning all logged data.
Usage when backend is running:
	- Replace ZZZZ with the port on which server is running.
$ curl http://localhost:ZZZZ/all_logs
*/
app.MapGet(
	"/all_logs",
	async (HttpContext context, LogsDbContext db) =>
	{
		return await db.Logs.ToListAsync();
	}
);

app.Run();
