using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using TaskpadderApi.Data;
using TaskpadderApi.Interfaces;
using TaskpadderApi.Services;

var builder = WebApplication.CreateBuilder(args);

Env.Load("./.env");
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<ITodoServices, TodoServices>();

string dbConnStr = Environment.GetEnvironmentVariable("DB_CONN_STRING");

builder.Services.AddDbContext<TaskpadDbContext>(options =>
    options.UseMySql(dbConnStr, new MySqlServerVersion(new Version(8, 0, 43))
    ).UseSnakeCaseNamingConvention()
    );

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
