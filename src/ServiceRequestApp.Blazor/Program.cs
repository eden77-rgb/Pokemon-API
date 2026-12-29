using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ServiceRequestApp.Blazor;
using ServiceRequestApp.Blazor.Services;


var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.Logging.ClearProviders();


builder.RootComponents.Add<App>("#app");

builder.RootComponents.Add<HeadOutlet>("head::after");

var apiBaseUrl = builder.Configuration["ApiBaseUrl"]
    ?? throw new InvalidOperationException("ApiBaseUrl is missing from the frontend configuration.");

builder.Services.AddScoped(sp => new HttpClient 
{ 
    BaseAddress = new Uri(apiBaseUrl, UriKind.Absolute)
});


builder.Services.AddScoped<IPokemonService, PokemonService>();

await builder.Build().RunAsync();
