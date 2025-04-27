using System;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using backend.src.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Namotion.Reflection;
using NSwag;

var builder = WebApplication.CreateBuilder(args);

var loginBypass = false;

builder.Services.AddCors(options =>
{
	options.AddPolicy(
		"AllowFrontend",
		policy =>
		{
			policy
				.WithOrigins("https://food.jakobtor.casa")
				.AllowAnyHeader()
				.AllowAnyMethod()
				.AllowCredentials();
		}
	);
});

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

	builder.Services.AddDbContext<TrsDbContext>(options =>
		options.UseSqlite("Data Source=data/logs.db")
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

app.Use(
	async (context, next) =>
	{
		var sessionContext = context.RequestServices.GetRequiredService<SessionContext>();

		if (loginBypass)
		{
			sessionContext.UserId = Guid.Parse("00000000-0000-0000-0000-000000000001");
			sessionContext.LiuId = "fakeuser";
			sessionContext.Role = Role.User;

			await next(context);
			return;
		}

		context.Request.Query.TryGetValue("SessionId", out var sessionId);
		Console.WriteLine($"SessionId: {sessionId}");
		string authHeader = context.Request.Headers["Authorization"];
		Console.WriteLine($"AuthHeader: {authHeader}");
		var isGuid = Guid.TryParse(context.Request.Cookies["session_id"], out Guid sessionToken);
		var isLogin = context.Request.Path.StartsWithSegments("/login");
		var isSeed = context.Request.Path.StartsWithSegments("/seed");

		if (isLogin || isSeed)
		{
			await next(context);
			return;
		}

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

		if (session.Expiry < DateTime.Now)
		{
			db.Session.Remove(session);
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
