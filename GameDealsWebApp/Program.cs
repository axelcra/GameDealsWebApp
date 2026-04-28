using GameDealsWebApp.Components;
using GameDealsWebApp.Components.Pages;
using GameDealsWebApp.Data;
using GameDealsWebApp.Services;
using Microsoft.EntityFrameworkCore;

using Radzen;
var builder = WebApplication.CreateBuilder(args);


builder.Services.AddRadzenComponents();
// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<CartService>();
builder.Services.AddScoped<SubmissionService>();
builder.Services.AddScoped<ReviewService>();
builder.Services.AddScoped<AdminService>();
builder.Services.AddHttpClient(string.Empty, lclient =>
{
    client.DefaultRequestHeaders.Add("User-Agent", "GameDealsWebApp/1.0");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();