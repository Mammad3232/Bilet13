using Bilet13.DAL;
using Bilet13.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Bilet13
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 5;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireDigit = true;
                options.User.RequireUniqueEmail = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromSeconds(5);
            }).AddDefaultTokenProviders().AddEntityFrameworkStores<AppDbContext>();
            builder.Services.AddDbContext<AppDbContext>(opt =>
            {
                opt.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Database=Bilet13;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Application Name=\"SQL Server Management Studio\";Command Timeout=0");
            });
            var app = builder.Build();
            app.UseAuthentication();
            app.UseAuthorization();

            app. MapControllerRoute(
            name: "areas",
            pattern: "{area:exists}/{Controller=Dashboard}/{action=Index}/{id?}"
          );

            app.MapControllerRoute(
            name: "default",
            pattern: "{Controller=Home}/{action=Index}/{id?}"
          );

            app.UseStaticFiles();
            app.Run();
        }
    }
}
