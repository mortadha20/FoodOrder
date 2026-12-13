using FoodOrder.Web.Client.Components;
using FoodOrder.Web.Client.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<Routes>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.RootComponents.Add<FoodOrder.Web.Client.Components.Routes>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5047/";

builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddScoped<ITokenStorage, TokenStorage>();
builder.Services.AddScoped<AuthenticationStateProvider, JwtAuthenticationStateProvider>();
builder.Services.AddScoped<IApiClient, ApiClient>();
builder.Services.AddScoped<CartService>();
builder.Services.AddTransient<AuthMessageHandler>();

builder.Services.AddHttpClient("FoodOrder.Api", client => client.BaseAddress = new Uri(apiBaseUrl))
    .AddHttpMessageHandler<AuthMessageHandler>();
builder.Services.AddHttpClient("FoodOrder.Api.Raw", client => client.BaseAddress = new Uri(apiBaseUrl));

builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("FoodOrder.Api"));

await builder.Build().RunAsync();
