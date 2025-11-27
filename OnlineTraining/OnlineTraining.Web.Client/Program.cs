using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using OnlineTraining.Shared.Services;
using OnlineTraining.Web.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Add device-specific services used by the OnlineTraining.Shared project
builder.Services.AddSingleton<IFormFactor, FormFactor>();

await builder.Build().RunAsync();
