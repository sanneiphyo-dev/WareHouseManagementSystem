using WareHouseManagementSystem.App.Components;
using WareHouseManagementSystem.App.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"] ?? "https://localhost:7194";
builder.Services.AddHttpClient(AuthApiClient.ClientName, client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.DefaultRequestVersion = System.Net.HttpVersion.Version20;
    client.DefaultVersionPolicy = HttpVersionPolicy.RequestVersionOrLower;
})
.ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
{
    PooledConnectionLifetime = TimeSpan.FromMinutes(10),
    PooledConnectionIdleTimeout = TimeSpan.FromMinutes(5),
    MaxConnectionsPerServer = 32,
    EnableMultipleHttp2Connections = true,
    AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate | System.Net.DecompressionMethods.Brotli
});

builder.Services.AddScoped<AuthSessionService>();
builder.Services.AddScoped<AuthApiClient>();
builder.Services.AddScoped<WmsApiClient>();
builder.Services.AddScoped<MasterDataCacheService>();
builder.Services.AddScoped<SidebarStateService>();
builder.Services.AddScoped<NavigationHistoryService>();
builder.Services.AddScoped<ToastService>();
builder.Services.AddSingleton<ProductImageService>();
builder.Services.AddSingleton<UserAvatarService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.UseStaticFiles();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
