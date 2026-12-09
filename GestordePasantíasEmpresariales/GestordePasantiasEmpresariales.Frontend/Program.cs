using GestordePasantiasEmpresariales.Frontend.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using GestordePasantiasEmpresariales.Frontend;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:7079/")
});

builder.Services.AddScoped<StudentApiService>();

builder.Services.AddScoped<InternshipApiService>();

builder.Services.AddScoped<SupervisorApiService>();

await builder.Build().RunAsync();



