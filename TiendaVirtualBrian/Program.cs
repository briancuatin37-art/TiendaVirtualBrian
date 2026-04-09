using Microsoft.EntityFrameworkCore;
using TiendaVirtualBrian.Data;

var builder = WebApplication.CreateBuilder(args);

// CONEXIÓN A SQL SERVER (SSMS)
builder.Services.AddDbContext<TiendaContext>(options =>
    options.UseSqlServer("Server=localhost;Database=TiendaVirtualBrian;Trusted_Connection=True;TrustServerCertificate=True;"));

builder.Services.AddControllersWithViews();

var app = builder.Build();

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