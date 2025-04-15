using System.Net;
using backend.src.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using NSwag;

var builder = WebApplication.CreateBuilder(args);

if (builder.Environment.IsDevelopment())
{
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

app.UseSession();

app.Use(
	async (context, next) =>
	{
		var userId = context.Session.GetString("userId");
		var liuid = context.Session.GetString("liuid");
		var isLogin = context.Request.Path.StartsWithSegments("/login");

		if (!isLogin && userId == null)
		{
			context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
			return;
		}

		await next(context);
	}
);

app.Run();
