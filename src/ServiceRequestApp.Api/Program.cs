using Microsoft.EntityFrameworkCore;
using ServiceRequestApp.Api.Endpoints;
using ServiceRequestApp.Application.Interfaces;
using ServiceRequestApp.Infrastructure.Data;
using ServiceRequestApp.Infrastructure.Repositories;
using ServiceRequestApp.Service.Services;
using System.Text.Json.Serialization;
using ServiceRequestApp.Domain.Entities;
using ServiceRequestApp.Domain.Enums;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using System.Text;


var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();


builder.Services.AddCors(options =>
{
    var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

    options.AddPolicy("BlazorPolicy", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});


builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});


builder.Services.AddEndpointsApiExplorer();


var databaseProvider = builder.Configuration["Database:Provider"] ?? "SqlServer";
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (databaseProvider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
    {
        options.UseSqlite(
            connectionString,
            sqliteOptions => sqliteOptions.MigrationsAssembly("ServiceRequestApp.Infrastructure.Sqlite"));
    }
    else if (databaseProvider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
    {
        options.UseSqlServer(
            connectionString,
            sqlOptions => sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(10),
                errorNumbersToAdd: null));
    }
    else
    {
        throw new InvalidOperationException(
            $"Database provider '{databaseProvider}' is not supported. Use 'SqlServer' or 'Sqlite'.");
    }
});


builder.Services.AddScoped<IPokemonRepository, PokemonRepository>();

builder.Services.AddScoped<IPokemonService, PokemonService>();


var app = builder.Build();


using (var scope = app.Services.CreateScope()) 
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    context.Database.Migrate();

    if (!context.Pokemons.Any())
    {
        var csvPath = Path.Combine(AppContext.BaseDirectory, "pokemons.csv");

        if (File.Exists(csvPath))
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                PrepareHeaderForMatch = args => args.Header.ToLower(),
                Delimiter = ";"
            };

            using var reader = new StreamReader(csvPath, Encoding.UTF8);
            using var csv = new CsvReader(reader, config);

            var records = csv.GetRecords<dynamic>().ToList();

            foreach (var record in records)
            {
                var pokemon = new Pokemon
                {
                    // Id = int.Parse(record.n),
                    Name = record.pokemon,
                    Type = Enum.Parse<PokemonType>(record.type, true),
                    Type2 = string.IsNullOrEmpty(record.type2) ? null : Enum.Parse<PokemonType>(record.type2, true),
                    SubEvolution = record.sub_evolution,
                    Evolution = record.evolution,
                    MegaEvolution = record.mega_evolution,
                    Region = record.region,
                    Generation = int.Parse(record.generation),
                    Image = record.sprite
                };

                context.Pokemons.Add(pokemon);
            }

            context.SaveChanges();
        }
    }
}

app.UseCors("BlazorPolicy");

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapPokemonEndpoints();

app.Run();
