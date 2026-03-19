using Application;
using Application.Auth;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MyTwitter;
using MyTwitter.API;
using MyTwitter.API.TestsAPI;
using Persistence;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Json;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console(
        outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}"
    )
    .WriteTo.File(
        path: "logs/log-.json",
        rollingInterval: RollingInterval.Day,
        restrictedToMinimumLevel: LogEventLevel.Information,
        formatter: new JsonFormatter()
        )
    .WriteTo.File(
        path: "logs/log-.txt",
        rollingInterval: RollingInterval.Day,
        restrictedToMinimumLevel: LogEventLevel.Information,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
    )
    .CreateBootstrapLogger();

builder.Host.UseSerilog();

builder.Services.Configure<PostgresConnectionSettings>(builder.Configuration.GetSection("DbContextOptions"));
builder.Services.AddDbContext<MyTwitterContext>((sp, options) =>
{
    var dbOptions = sp.GetRequiredService<IOptions<PostgresConnectionSettings>>();
    options.UseNpgsql(dbOptions.Value.GetConnectionString());
});

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddStorage(builder.Configuration);
builder.Services.AddJwtAuth(builder.Configuration);

builder.Services.AddApplicationServices();
builder.Services.AddValidators();

var app = builder.Build();

app.UsePathBase("/api");
app.MapTestS3Endpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseSerilogRequestLogging();

app.UseAuthentication();
app.UseAuthorization();

app.Lifetime.ApplicationStarted.Register(() =>
{
    var urlList = builder.Configuration["ASPNETCORE_URLS"];

    Log.Information("Приложение успешно запущено и слушает: {Urls}", urlList);
});

app.MapUserEndpoints();
app.MapAuthEndpoints();

app.Run();

