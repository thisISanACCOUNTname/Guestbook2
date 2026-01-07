using Guestbook.Data;
using Microsoft.EntityFrameworkCore;

namespace Guestbook
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Register EF Core DbContext using SQLite from configuration
            builder.Services.AddDbContext<GuestbookContext>(options =>
                options.UseSqlite(builder.Configuration.GetConnectionString("Guestbook") ?? "Data Source=guestbook.db"));

            var app = builder.Build();

            // Apply migrations automatically in development (optional). In production, prefer explicit migrations.
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<GuestbookContext>();
                db.Database.Migrate();
            }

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

            // Area route - make sure area controllers (e.g., Admin) are reachable via /{area}/{controller}/{action}
            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
