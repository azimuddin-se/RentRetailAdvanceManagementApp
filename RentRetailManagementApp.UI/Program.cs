using Microsoft.FluentUI.AspNetCore.Components;
using MudBlazor;
using MudBlazor.Services;
using RentRetailManagement.API.IService;
using RentRetailManagement.API.Service;
using RentRetailManagementApp.UI.Components;
using SessionManager.ISessionManager;
using SessionManager.SessionManager;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddServerSideBlazor().AddHubOptions(options =>
{
    options.MaximumReceiveMessageSize = 104857600; //100MB 
    //options.ClientTimeoutInterval = TimeSpan.FromMinutes(15); // default 30s
    //options.HandshakeTimeout = TimeSpan.FromMinutes(2); // default 15s
    //options.KeepAliveInterval = TimeSpan.FromSeconds(30); // send ping every 30s
    //options.MaximumParallelInvocationsPerClient = 10;
});

builder.Services.AddBlazorBootstrap();
builder.Services.AddMudServices(config =>
{
    config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.BottomRight;
    config.SnackbarConfiguration.HideTransitionDuration = 200;
    config.SnackbarConfiguration.ShowTransitionDuration = 200;
    config.SnackbarConfiguration.VisibleStateDuration = 8000;
    config.SnackbarConfiguration.SnackbarVariant = Variant.Filled;
});

//builder.Services.AddTransient<DataAccessManager>();
//builder.Services.AddTransient<ISM_Repo, SM_Repo>();
builder.Services.AddTransient<ISessionStorageService, SessionStorageService>();
builder.Services.AddScoped<IApiService, ApiService>();

var rentApiUrl = builder.Configuration["apiurl:rentapiurl"];
builder.Services.AddHttpClient<IApiService, ApiService>(client =>
{
    client.BaseAddress = new Uri(rentApiUrl); // Your API Base URL
});

builder.Services.AddFluentUIComponents();
builder.Services.AddHttpClient();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseStatusCodePagesWithRedirects("/Error?statusCode={0}");
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
