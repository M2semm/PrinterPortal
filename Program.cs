using PrinterPortal;
using PrinterPortal.Components;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Registreer Entity Framework DbContext
// Milestone 3B fase 2: Gebruik SQLite database voor echte persistentie
builder.Services.AddDbContext<PrinterDbContext>(options =>
    options.UseSqlite("Data Source=printers.db"));

// Registreer de PrinterService (nu met DbContext dependency)
// Scoped lifecycle zodat elke request zijn eigen DbContext krijgt
builder.Services.AddScoped<PrinterService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();