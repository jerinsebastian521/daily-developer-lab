using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRateLimiter(options =>
{
	options.RejectionStatusCode = 429;

	options.AddFixedWindowLimiter("fixed", config =>
	{
		config.PermitLimit = 5;
		config.Window = TimeSpan.FromSeconds(30);
		config.QueueLimit = 0;
		config.AutoReplenishment = true;
	});
});

var app = builder.Build();

app.UseRateLimiter();

app.MapGet("/api/products", () =>
{
	return Results.Ok(new
	{
		Message = "Request successful"
	});
})
.RequireRateLimiting("fixed");

app.MapGet("/api/health", () =>
{
	return Results.Ok("API is healthy");
});

app.Run();