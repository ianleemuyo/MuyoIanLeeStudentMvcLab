using Microsoft.EntityFrameworkCore;
using StudentMvcLab.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(o => o.UseSqlite(builder.Configuration.GetConnectionString("Default")));
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
    SeedData.Run(db);
}

app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute("default", "{controller=Courses}/{action=Index}/{id?}");
app.Run();
