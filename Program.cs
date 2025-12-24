using ClaimBasedAuth.Authorization.Handlers;
using ClaimBasedAuth.Authorization.Requirements;
using ClaimBasedAuth.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ClaimBasedAuth
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();
            //builder.Services.AddScoped<IAuthorizationHandler, RegionHandler>();
            builder.Services.AddScoped<IAuthorizationHandler, EditProductHandler>();


            builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
                .AddEntityFrameworkStores<ApplicationDbContext>();
            builder.Services.AddControllersWithViews();
            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("Premium Access", p =>
                {
                    p.RequireClaim("UserType", "Premium");
                });
                options.AddPolicy("Free Access", p =>
                {
                    p.RequireClaim("UserType", "Free");
                });
                options.AddPolicy("Edit Access", p =>
                {
                    p.Requirements.Add(new EditProductRequirement());
                });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            // Ensure authentication middleware is used before authorization
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();
            //await SeedData.InitializeUser(app.Services);

            app.Run();
        }
    }
}