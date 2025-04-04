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

app.MapControllers();

app.UseSession();

app.Use(
	async (context, next) =>
	{
		try
		{
			Console.WriteLine(context.Request.Cookies.First());
		}
		catch { }

		var userId = context.Session.GetString("userId");
		Console.WriteLine($"userid: {userId}");

		var isLogin = context.Request.Path.StartsWithSegments("/login");
		Console.WriteLine($"{isLogin} {context.Request.Path}");

		if (!isLogin && userId == null)
		{
			Console.WriteLine("userId null");
			context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
			return;
		}

		await next(context);
	}
);

app.Use(
	async (context, next) =>
	{
		var sessionCookie = context.Request.Cookies["session_token"] ?? "no cookie";
		Console.WriteLine(sessionCookie);
		Console.WriteLine(
			"Cookie bytes: " + string.Join(",", System.Text.Encoding.UTF8.GetBytes(sessionCookie))
		);
		Console.WriteLine(
			"Cookie base64: "
				+ Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(sessionCookie))
		);
		await next(context);
	}
);

app.Run();
