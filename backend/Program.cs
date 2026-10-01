using CarAggregator.Api.Data;
using CarAggregator.Api.Ingestion;
using CarAggregator.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddListingIngestion(builder.Configuration);

var connectionString = ConnectionStrings.Resolve(builder.Configuration);
if (string.IsNullOrWhiteSpace(connectionString))
{
    connectionString = "Host=127.0.0.1;Port=5432;Database=caragg;Username=postgres;Password=postgres";
}

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString).UseSnakeCaseNamingConvention());

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        var origin = builder.Configuration["FrontendOrigin"] ?? "http://127.0.0.1:43123";
        policy.WithOrigins(origin, "http://localhost:43123")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var ingestMode = args.Any(arg => arg.Equals("ingest", StringComparison.OrdinalIgnoreCase));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors();
app.MapControllers();

try
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (await db.Database.CanConnectAsync())
    {
        await db.Database.MigrateAsync();

        if (ingestMode)
        {
            var runner = scope.ServiceProvider.GetRequiredService<IngestionRunner>();
            var result = await runner.RunAsync();
            foreach (var source in result.Sources)
            {
                app.Logger.LogInformation(
                    "Ingest {Source}: scraped={Scraped} upserted={Upserted} error={Error}",
                    source.SourceName,
                    source.Scraped,
                    source.Upserted,
                    source.Error);
            }

            app.Logger.LogInformation("Ingestion complete. Total upserted={Total}", result.TotalUpserted);
            return;
        }

        var useMockSeed = builder.Configuration.GetValue("Ingestion:UseMockSeed", false);
        if (useMockSeed && !await db.Vehicles.AnyAsync())
            await CatalogSeed.EnsureAsync(db);
    }
}
catch (Exception ex)
{
    app.Logger.LogWarning(ex, "Database migration skipped.");
}

app.Run();
