using Gest_Hotel.Models;
using Microsoft.EntityFrameworkCore;
using Gest_Hotel.Data;
using Microsoft.AspNetCore.Identity;

namespace Gest_Hotel
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<GestionHotelContext>(options=> options.UseSqlServer(builder.Configuration.GetConnectionString("gestionHotelContextConnection")));
            builder.Services.AddDbContext<Gest_HotelContext>(options =>options.UseSqlServer(builder.Configuration.GetConnectionString("gestionHotelContextConnection")));

            builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true).AddEntityFrameworkStores<Gest_HotelContext>();
            builder.Services.AddRazorPages();
            var app = builder.Build();
            app.MapRazorPages();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
