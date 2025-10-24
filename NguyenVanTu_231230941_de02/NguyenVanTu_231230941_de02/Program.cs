using Microsoft.EntityFrameworkCore;
using NguyenVanTu_231230941_de02.Models;

var builder = WebApplication.CreateBuilder(args);


var ConnectString = builder.Configuration.GetConnectionString("Connection");
builder.Services.AddDbContext<nvtappDbContex>(Options => Options.UseSqlServer(ConnectString));

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/nvtHome/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=nvtHome}/{action=Index}/{id?}");

app.Run();
