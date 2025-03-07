using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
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

public class User
{
    [Key]
    public required int Id {get; set; }
    
    // Unique
    public required string LiU_ID {get; set;}
    public string AccessToken {get; set;} = ""; // TODO: is this a hack???
    public string RefreshToken {get; set;} = ""; 
}

public class TimeReport
{
    [Key, ForeignKey("User")]
    public required int UserId {get; set; }
    
    [Key, ForeignKey("Assignment")]
    public required int AssignmentId {get; set; }

    [Key]
    //TODO: Är `Da 
    public DateTime day {get; set; }

// TODO: ANVÄND `Duration` datatyp iställtet?
    public int hours {get; set; }
    public int minutes {get; set; }
}

public class Assignment
{
    [Key]
    public required int Id {get; set;}
    public required string GroupId {get; set;} 
    public required string Activity {get; set;}
    public required string ProjectName {get; set;}
    public required DateTime StartDate {get; set;} // What data type for date?
    public DateTime? EndDate { get; set; }
}

public class Favourites
{
    [Key, ForeignKey("User")]
    public required int UserId {get; set;}

    [Key, ForeignKey("Assignment")]
    public required int AssignmentId {get; set;}
}


public class Session
{
    [Key]
    public required int Id {get; set;}

    [ForeignKey("User")]
    public required int UserId {get; set;}

    public required string SessionToken {get; set;}
    public required DateTime Expiry {get; set;}
}