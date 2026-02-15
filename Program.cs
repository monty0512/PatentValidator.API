using PatentValidator.API.Services;
using PatentValidator.API.Configuration;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog - Simplified
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/patent-validator-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173") // React dev servers
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Configure HttpClient
builder.Services.AddHttpClient();

// Bind configuration
builder.Services.Configure<ApiSettings>(builder.Configuration.GetSection("ApiSettings"));

// Register services
builder.Services.AddScoped<IPatentService, PatentService>();
builder.Services.AddScoped<IPatentsViewService, PatentsViewService>();
builder.Services.AddScoped<IGeminiService, GeminiService>();
builder.Services.AddScoped<ITranslationService, TranslationService>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();

app.UseCors("AllowReactApp");

app.UseAuthorization();

app.MapControllers();

Console.WriteLine("========================================");
Console.WriteLine("🚀 Patent Validator API iniciando...");
Console.WriteLine("========================================");

try
{
    Log.Information("Patent Validator API starting...");
    
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application failed to start");
    Console.WriteLine($"❌ Error: {ex.Message}");
}
finally
{
    Log.CloseAndFlush();
}
