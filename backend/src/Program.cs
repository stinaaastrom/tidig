using System;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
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
	if (loginBypass)
	{
		builder.Configuration["LoginBypass"] = "bypass";
	}
	Console.WriteLine($"LoginBypass: {loginBypass}");

	builder.Services.AddOpenApiDocument(options =>
	{
		options.PostProcess = document =>
		{
			document.Info = new OpenApiInfo { Version = "v1", Title = "TRS API" };
		};
	});

	builder.Services.AddEndpointsApiExplorer();

	builder.Services.AddDbContext<TrsDbContext>(options =>
		options.UseSqlite("Data Source=data/logs.db")
	);
}
else
{
	builder.Services.AddDbContext<TrsDbContext>(options =>
		options.UseSqlServer(builder.Configuration["SqlServerConnectionString"])
	);
}

builder.Services.AddControllers(); // TODO: DONT ADD DEBUGCONTROLLER INN PROD

builder
	.Services.AddControllers()
	.AddJsonOptions(options =>
	{
		options.JsonSerializerOptions.Converters.Add(new DateTimeOffsetConverter());
		options.JsonSerializerOptions.Converters.Add(new DateTimeConverter());
	});

builder
	.Services.AddControllers()
	.AddJsonOptions(options =>
	{
		options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
	});

builder.Services.AddScoped<SessionContext>(); // Our session context

builder.Services.AddHostedService<SessionCleanupService>();

builder.Services.AddSingleton<IConfiguration>(builder.Configuration);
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

		string[] publicPaths = ["/login", "/seed", "/reset", "/sso-uri", "/auth"];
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
			.Sessions.Include(session => session.User)
			.FirstOrDefaultAsync(session => session.Id == sessionToken);

		if (session == null)
		{
			context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
			context.Response.ContentType = "text/plain";
			await context.Response.WriteAsync("Unauthorized session null");
			return;
		}

		if (session.ExpiresOn < DateTime.Now)
		{
			// TODO: Many copy paste same code, move to funciton
			var clientApp = context.RequestServices.GetRequiredService<ClientApplicationService>();
			if (clientApp.app == null)
			{
				db.Sessions.Remove(session);
				await db.SaveChangesAsync();
				context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
				context.Response.ContentType = "text/plain";
				await context.Response.WriteAsync("Session expired");
				return;
			}

			var account = await clientApp.app.GetAccountAsync(session.User.AccountId);

			if (account == null)
			{
				db.Sessions.Remove(session);
				await db.SaveChangesAsync();
				context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
				context.Response.ContentType = "text/plain";
				await context.Response.WriteAsync("Session expired");
				return;
			}

			var res = await clientApp
				.app.AcquireTokenSilent(clientApp.scopes, account)
				.ExecuteAsync();

			bool isAdmin = res.ClaimsPrincipal.Claims.Any(c =>
				c.Type == "roles" && c.Value == "trsAdmin"
			);
			bool isUser = res.ClaimsPrincipal.Claims.Any(c =>
				c.Type == "roles" && c.Value == "trsUser"
			);

			Role role;
			if (isAdmin)
				role = Role.Admin;
			else if (isUser)
				role = Role.User;
			else
			{
				db.Sessions.Remove(session);
				await db.SaveChangesAsync();
				context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
				context.Response.ContentType = "text/plain";
				await context.Response.WriteAsync("Session expired");
				return;
			}

			session.Role = role;
			session.User.LiuId = res.Account.Username.Split('@')[0];
			session.User.Email = res.ClaimsPrincipal.Claims.First(c => c.Type == "email").Value;
			session.User.Name = res.ClaimsPrincipal.Claims.First(c => c.Type == "name").Value;
			session.ExpiresOn = res.ExpiresOn;
			await db.SaveChangesAsync();
		}

		sessionContext.UserId = session.UserId;
		sessionContext.LiuId = session.User.LiuId;
		sessionContext.Role = session.Role;

		await next(context);
	}
);

app.Run();
