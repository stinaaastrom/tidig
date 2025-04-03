using backend.src.Models;
using Microsoft.EntityFrameworkCore;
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

app.Run();
