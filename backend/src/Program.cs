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

app.MapControllers();

app.Use(
	async (context, next) =>
	{
		// var isGuid = Guid.TryParse(context.Request.Cookies["session_token"], out Guid sessionToken);
		// var isLogin = context.Request.Path.StartsWithSegments("/login");
		// Console.WriteLine($"Login: {isLogin}");

		// if (!isLogin && !isGuid)
		// {
		// 	context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
		// 	await context.Response.WriteAsync("Unauthorized");
		// 	return;
		// }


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

		var sessionContext = context.RequestServices.GetRequiredService<SessionContext>();
		sessionContext.LiuId = session.User.LiuId;
		sessionContext.Role = session.Role;

		await next(context);
	}
);

app.Run();
