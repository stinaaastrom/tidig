using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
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
    options.UseSqlite("Data Source=logs.db"));

var app = builder.Build();

app.UseCors("AllowAnyOrigin");


/* 
Command for returning all logged data. 
Usage when backend is running: 
    - Replace ZZZZ with the port on which server is running.
    - Replace XXXX with whatever value you wan to post in the log. 
$ curl -X POST http://localhost:ZZZZ/log -H "Content-Type: application/json" -d '{"value": XXXX}'
*/
app.MapPost("/log", async ([FromBody] Log2 body, LogsDbContext db) =>
{
    db.Logs.Add(new Log { Value = body.Value });
    await db.SaveChangesAsync();
    // print to stdout too
    Console.WriteLine($"Logged value: {body.Value}");
    return Results.Ok();
});


app.MapPost("/log2", async (HttpContext context, LogsDbContext db) =>
{
    var json = await context.Request.ReadFromJsonAsync<Log2>();
    if(json != null){
        var value = json.Value;
        // db.Logs.Add(new Log { Value = value }); 
        // db.SaveChanges();
        // print to stdout too
        Console.WriteLine($"Logged value: {value}");
        return Results.Ok();
    }
    else {
        return Results.BadRequest();
    }

});

/* 
Command for returning all logged data. 
Usage when backend is running: 
    - Replace ZZZZ with the port on which server is running.
$ curl http://localhost:ZZZZ/all_logs
*/
app.MapGet("/all_logs", async (HttpContext context, LogsDbContext db) =>
{
    return await db.Logs.ToListAsync();
});

app.Run();

// Database context
public class LogsDbContext : DbContext
{
	public LogsDbContext(DbContextOptions<LogsDbContext> options)
		: base(options) { }

	public DbSet<Log> Logs => Set<Log>();
}

// Entity model
public class Log
{
	public int Id { get; set; }
	public int Value { get; set; }
}

public class Log2
{
	public int Value { get; set; }
}
