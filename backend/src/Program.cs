using System.Net;
using backend.src.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Namotion.Reflection;
using NSwag;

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

builder.Logging.AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.None);

builder.Services.AddDistributedMemoryCache(); // Used by session middleware

builder.Services.AddSession(options =>
{
	options.Cookie.Name = "session_token";
	options.IdleTimeout = TimeSpan.FromHours(2);
	options.Cookie.HttpOnly = true;
	options.Cookie.IsEssential = true;
});

builder.Services.AddControllers();

builder.Services.AddDbContext<TrsDbContext>(options =>
	options.UseSqlite("Data Source=data/logs.db")
);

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
			sessionContext.UserId = 0;
			sessionContext.LiuId = "fakeuser";
			sessionContext.Role = Role.User;

			await next(context);
			return;
		}

		var isGuid = Guid.TryParse(context.Request.Cookies["session_id"], out Guid sessionToken);
		var isLogin = context.Request.Path.StartsWithSegments("/login");

		if (isLogin)
		{
			await next(context);
			return;
		}

		if (!isGuid)
		{
			context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
			context.Response.ContentType = "text/plain";
			await context.Response.WriteAsync("Unauthorized");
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
			await context.Response.WriteAsync("Unauthorized");
			return;
		}

		sessionContext.UserId = session.UserId;
		sessionContext.LiuId = session.User.LiuId;
		sessionContext.Role = session.Role;

		await next(context);
	}
);

app.Run();
