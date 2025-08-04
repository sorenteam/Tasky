using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;
using Tasky.Components;
using Tasky.Data; // Your Components Namespace

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(); // Adding interactive components for server-side rendering

// Add MudBlazor for UI components
builder.Services.AddMudServices();

// Configure DbContext to use SQL Server
builder.Services.AddDbContext<TaskyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts(); // Use HSTS for production environments
}

app.UseHttpsRedirection(); // Enforce HTTPS redirection

app.UseAntiforgery(); // To prevent Cross-Site Request Forgery (CSRF)

app.MapStaticAssets(); // Maps static assets (like CSS, JS, images)

// Map Razor Components (Blazor Server)
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode(); // To enable server-side rendering with interactive components

app.Run();
