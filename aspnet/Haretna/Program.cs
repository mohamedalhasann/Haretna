using Haretna.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Haretna
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            var hasDatabase = !string.IsNullOrWhiteSpace(connectionString);

            if (!hasDatabase && !builder.Environment.IsDevelopment())
            {
                throw new InvalidOperationException("Configure ConnectionStrings:DefaultConnection for SQL Server.");
            }

            builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();
            builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>();
            builder.Services.Configure<SecurityStampValidatorOptions>(options => options.ValidationInterval = TimeSpan.Zero);
            builder.Services.AddControllersWithViews();
            builder.Services.AddRazorPages();

            var app = builder.Build();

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
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            app.MapRazorPages();

            if (hasDatabase)
            {
                await InitializeIdentityAsync(app);
            }

            app.Run();
        }

        private static async Task InitializeIdentityAsync(WebApplication app)
        {
            var email = app.Configuration["Admin:Email"]
                ?? throw new InvalidOperationException("Add Admin:Email to User Secrets.");
            var password = app.Configuration["Admin:Password"]
                ?? throw new InvalidOperationException("Add Admin:Password to User Secrets.");

            using var scope = app.Services.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            foreach (var role in new[] { "Admin", "Coordinator", "Resident" })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    CheckIdentityResult(await roleManager.CreateAsync(new IdentityRole(role)));
                }
            }

            var admin = await userManager.FindByEmailAsync(email);
            if (admin == null)
            {
                admin = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
                CheckIdentityResult(await userManager.CreateAsync(admin, password));
            }

            if (!await userManager.IsInRoleAsync(admin, "Admin"))
            {
                CheckIdentityResult(await userManager.AddToRoleAsync(admin, "Admin"));
            }
        }

        private static void CheckIdentityResult(IdentityResult result)
        {
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(result.Errors.First().Description);
            }
        }
    }
}
