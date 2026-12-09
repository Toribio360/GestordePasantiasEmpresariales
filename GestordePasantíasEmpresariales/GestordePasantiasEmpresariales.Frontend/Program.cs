using GestordePasantiasEmpresariales.Frontend;
using GestordePasantiasEmpresariales.Frontend.Services;
using GestordePasantiasEmpresariales.Frontend.Authentication;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Autenticacion y autorizacion
builder.Services.AddAuthorizationCore();

builder.Services.AddScoped<CustomAuthStateProvider>();

builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
    sp.GetRequiredService<CustomAuthStateProvider>());

// HttpClient con autenticacion JWT
builder.Services.AddScoped(sp =>
{
    var handler = new JwtAuthorizationHandler(
        sp.GetRequiredService<CustomAuthStateProvider>())
    {
        InnerHandler = new HttpClientHandler()
    };

    return new HttpClient(handler)
    {
        BaseAddress = new Uri("https://localhost:7079/")
    };
});

// Servicios existentes
builder.Services.AddScoped<StudentApiService>();
builder.Services.AddScoped<InternshipApiService>();
builder.Services.AddScoped<SupervisorApiService>();

// Servicio de autenticacion
builder.Services.AddScoped<AuthApiService>();

await builder.Build().RunAsync();
