using BonaoSells.Blazor.Components;
using BonaoSells.Blazor.Components.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// API base URL — both ApiService and AuthService share the same typed client
var apiBase = new Uri(builder.Configuration["ApiBaseUrl"] ?? "https://localhost:7135/");

builder.Services.AddHttpClient<ApiService>(client =>
{
    client.BaseAddress = apiBase;
});

// AuthService shares the same HttpClient factory
builder.Services.AddHttpClient<AuthService>(client =>
{
    client.BaseAddress = apiBase;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
