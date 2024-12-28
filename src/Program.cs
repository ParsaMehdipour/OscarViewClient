using Blazored.LocalStorage;
using Client;
using Client.Models;
using Client.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var baseAPIUrl = (Environment.GetEnvironmentVariable("OscarViewAPI_BaseUrl") ?? "https://oscarviewapi-dqefb6c5e3fuc9fa.canadaeast-01.azurewebsites.net/")!;

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(baseAPIUrl) }); // Web api base url

builder.Services.AddScoped<IAppointmentClientService, AppointmentClientService>();

builder.Services.AddScoped<AppointmentState>();

builder.Services.AddBlazoredLocalStorage();

await builder.Build().RunAsync();