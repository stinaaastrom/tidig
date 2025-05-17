using System;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using backend.src.Models;
using backend.src.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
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
			document.Info = new OpenApiInfo { Version = "v1", Title = "TIDIG API" };
		};
	});

	builder.Services.AddEndpointsApiExplorer();

	builder.Services.AddDbContext<TrsDbContext>(options =>
		options
			.UseSqlite(
				"Data Source=data/logs.db",
				o => o.UseQuerySplittingBehavior(QuerySplittingBehavior.SingleQuery)
			)
			.ConfigureWarnings(w => w.Throw(RelationalEventId.MultipleCollectionIncludeWarning))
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
			db.Sessions.Remove(session);
			await db.SaveChangesAsync();
			context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
			context.Response.ContentType = "text/plain";
			await context.Response.WriteAsync("Session expired");
			return;
		}

		sessionContext.UserId = session.UserId;
		sessionContext.LiuId = session.User.LiuId;
		sessionContext.Role = session.Role;

		await next(context);
	}
);

app.Run();
