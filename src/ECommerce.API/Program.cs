using ECommerce.API.Middleware;
using ECommerce.Application;
using ECommerce.Infrastructure;
using ECommerce.Persistence;
using Microsoft.OpenApi.Models;

// ---------------------------------------------------------------------------
// Build the host
// ---------------------------------------------------------------------------
var builder = WebApplication.CreateBuilder(args);

// -- Presentation layer services --
builder.Services.AddControllers();

// -- Swagger / OpenAPI (useful for students exploring the API) --
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title       = "ECommerce API",
        Version     = "v1",
        Description = "Sample Clean Code Architecture project for .NET 10 – educational template."
    });

    // Include XML documentation comments in Swagger UI.
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);
});

// -- Application layer (MediatR, FluentValidation, pipeline behaviours) --
builder.Services.AddApplicationServices();

// -- Infrastructure layer (email, date-time service) --
builder.Services.AddInfrastructureServices();

// -- Persistence layer (EF Core, repositories, unit of work) --
builder.Services.AddPersistenceServices(builder.Configuration);

// ---------------------------------------------------------------------------
// Build and configure the HTTP pipeline
// ---------------------------------------------------------------------------
var app = builder.Build();

// Global error handling must be the first middleware so all subsequent
// exceptions are caught and formatted as Problem Details.
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "ECommerce API v1");
        options.RoutePrefix = string.Empty; // Serve Swagger UI at the app root.
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
