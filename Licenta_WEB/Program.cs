using Microsoft.EntityFrameworkCore;
using Licenta_WEB.Data;
using Licenta_WEB.Features.Destinations.Create;
using Licenta_WEB.Features.Destinations.GetAll;
using Licenta_WEB.Features.Destinations.GetById;
using Licenta_WEB.Features.Destinations.Update;
using Licenta_WEB.Features.Destinations.Delete;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Configure PostgreSQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Register handlers
builder.Services.AddScoped<CreateDestinationHandler>();
builder.Services.AddScoped<GetAllDestinationsHandler>();
builder.Services.AddScoped<GetDestinationByIdHandler>();
builder.Services.AddScoped<UpdateDestinationHandler>();
builder.Services.AddScoped<DeleteDestinationHandler>();
var app = builder.Build();

// Map endpoints
app.MapCreateDestinationEndpoint();
app.MapGetAllDestinationsEndpoint();
app.MapGetDestinationByIdEndpoint();
app.MapUpdateDestinationEndpoint();
app.MapDeleteDestinationEndpoint();
app.MapGet("/test-db", async (ApplicationDbContext db) =>
{
    var canConnect = await db.Database.CanConnectAsync();

    return canConnect
        ? Results.Ok("Conexiunea la PostgreSQL a fost realizata cu succes!")
        : Results.Problem("Nu s-a putut realiza conexiunea la PostgreSQL.");
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild",
    "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
    {
        var forecast = Enumerable.Range(1, 5).Select(index =>
                new WeatherForecast(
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