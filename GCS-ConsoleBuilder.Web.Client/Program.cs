using GCS_ConsoleBuilder.Shared.Services;
using GCS_ConsoleBuilder.Web.Client.Services;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Add device-specific services used by the GCS_ConsoleBuilder.Shared project
builder.Services.AddSingleton<IFormFactor, FormFactor>();
builder.Services.AddScoped<ComponentLogic>();
builder.Services.AddScoped<SaveService>();

await builder.Build().RunAsync();
