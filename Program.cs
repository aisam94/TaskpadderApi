using System.Threading.RateLimiting;
using DotNetEnv;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using TaskpadderApi.Data;
using TaskpadderApi.Interfaces;
using TaskpadderApi.Services;
using TodolisterApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

Env.Load("./.env");
string dbConnStr = Environment.GetEnvironmentVariable("DB_CONN_STRING") ?? throw new InvalidOperationException("Database connection is not configured properly.");
string clientBaseUrl = Environment.GetEnvironmentVariable("CLIENT_BASE_URL") ?? throw new InvalidOperationException("Client base url is not configured.");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddLogging();
builder.Services.AddHealthChecks();
builder.Services.AddScoped<ITodoServices, TodoServices>();
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddDbContext<TaskpadDbContext>(options =>
    options.UseMySql(dbConnStr, new MySqlServerVersion(new Version(8, 0, 43))
    ).UseSnakeCaseNamingConvention()
    );
builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowClient",
            policy =>
            {
                policy.WithOrigins(clientBaseUrl)
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
    });
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("fixedLimiter", opt =>
    {
        opt.PermitLimit = 5; // maximum request allowed per window
        opt.Window = TimeSpan.FromSeconds(10); // time frame for window reset
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 0; // if request exceed, reject immediately
    });
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowClient");
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/healthz");
app.UseRateLimiter();

app.Run();