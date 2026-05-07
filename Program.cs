using BlazorFullStack.Components;
using Microsoft.EntityFrameworkCore; // 1. Add this
using BlazorFullStack.Data;          // 2. Add this (assuming your namespace)

var builder = WebApplication.CreateBuilder(args);

// --- DATABASE CONFIGURATION ---
// 3. Get the connection string from appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Data Source=app.db";

// 4. Register the DbContext as a Service
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));
// ------------------------------

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// --- DATABASE AUTO-MIGRATION (Optional but handy) ---
// This automatically creates the .db file if it doesn't exist on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}
// ----------------------------------------------------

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