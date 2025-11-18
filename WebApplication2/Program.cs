using Microsoft.EntityFrameworkCore; // Make sure this using statement is at the top
using WebApplication2.Data;

var builder = WebApplication.CreateBuilder(args);

// --- 1. CONFIGURATION PHASE (BEFORE app.Build()) ---

// Add services to the container.
builder.Services.AddControllersWithViews();

// >>>>>>>>> MOVE THESE LINES UP HERE <<<<<<<<<
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AplicationsDbContext>(options =>
    options.UseSqlServer(connectionString));
// >>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>

var app = builder.Build(); // <-- Build the app ONLY after all services are added

// --- 2. MIDDLEWARE PHASE (AFTER app.Build()) ---

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();