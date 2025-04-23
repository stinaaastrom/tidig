using System.Net;
using backend.src.Models;
using backend.src.Services;
using Microsoft.EntityFrameworkCore;
using NSwag;

DotNetEnv.Env.Load();
var builder = WebApplication.CreateBuilder(args);

var loginBypass = false;

if (builder.Environment.IsDevelopment())
{
	loginBypass = args.Contains("--login-bypass");
	Console.WriteLine($"LoginBypass: {loginBypass}");

	builder.Services.AddOpenApiDocument(options =>
	{
		options.PostProcess = document =>
		{
			document.Info = new OpenApiInfo { Version = "v1", Title = "TRS API" };
		};
	});
	builder.Services.AddEndpointsApiExplorer();
}

// builder.Logging.AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.None);

builder.Services.AddControllers();

builder.Services.AddDbContext<TrsDbContext>(options =>
	options.UseSqlite("Data Source=data/logs.db")
);

builder.Services.AddScoped<SessionContext>(); // Our session context

builder.Services.AddSingleton<IConfiguration>(builder.Configuration);
builder.Services.AddSingleton<ConfigService>(); // Makes environment variables accessible

builder.Services.AddSingleton<ClientApplicationService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
	app.UseOpenApi();
	app.UseSwaggerUi();
	app.UseReDoc(options =>
	{
		options.Path = "/redoc";
	});
}

app.UseCors("AllowFrontend");

app.Use(
	async (context, next) =>
	{
		var method = context.Request.Method;
		var path = context.Request.Path;
		var time = DateTime.UtcNow.ToString("o");
		Console.WriteLine($"[Route Access] {time} - {method} {path}");
		await next();
	}
);

app.MapControllers();

// TODO: Should move to its own file
app.Use(
	async (context, next) =>
	{
		var sessionContext = context.RequestServices.GetRequiredService<SessionContext>();

		if (loginBypass)
		{
			sessionContext.UserId = Guid.Parse(
				DotNetEnv.Env.GetString("BypassUserId") ?? "00000000-0000-0000-0000-000000000001"
			);
			sessionContext.LiuId = DotNetEnv.Env.GetString("BypassLiuId") ?? "fakeuser";

			if (!Enum.TryParse<Role>(DotNetEnv.Env.GetString("BypassRole"), out var role))
			{
				role = Role.User;
			}
			sessionContext.Role = role;
			Console.WriteLine(
				$"[Login Bypass] {sessionContext.UserId} {sessionContext.LiuId} {role}"
			);

			await next(context);
			return;
		}

		string[] publicPaths = ["/login", "/seed", "/sso-uri", "/auth"];
		foreach (var path in publicPaths)
		{
			if (context.Request.Path.StartsWithSegments(path))
			{
				await next(context);
				return;
			}
		}

		var isGuid = Guid.TryParse(context.Request.Cookies["session_id"], out Guid sessionToken);
		if (!isGuid)
		{
			context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
			context.Response.ContentType = "text/plain";
			await context.Response.WriteAsync("Unauthorized no session");
			return;
		}

		var db = context.RequestServices.GetRequiredService<TrsDbContext>();

		var session = await db
			.Session.Include(session => session.User)
			.FirstOrDefaultAsync(session => session.Id == sessionToken);

		if (session == null)
		{
			context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
			context.Response.ContentType = "text/plain";
			await context.Response.WriteAsync("Unauthorized session null");
			return;
		}

		sessionContext.UserId = session.UserId;
		sessionContext.LiuId = session.User.LiuId;
		sessionContext.Role = session.Role;

		await next(context);
	}
);

app.Run();
