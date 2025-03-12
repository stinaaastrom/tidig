using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using backend.src;
using backend.src.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NSwag;

var builder = WebApplication.CreateBuilder(args);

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

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
	// Add OpenAPI 3.0 document serving middleware
	// Available at: http://localhost:<port>/swagger/v1/swagger.json
	app.UseOpenApi();

	// Add web UIs to interact with the document
	// Available at: http://localhost:<port>/swagger
	app.UseSwaggerUi(); // UseSwaggerUI Protected by if (env.IsDevelopment())
	// Add ReDoc UI to interact with the document
	// Available at: http://localhost:<port>/redoc
	app.UseReDoc(options =>
	{
		options.Path = "/redoc";
	});
}

app.UseRouting();

app.SetupRoutes();

app.Run();
