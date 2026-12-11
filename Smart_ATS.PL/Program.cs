using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Smart_ATS.BLL.Services;
using Smart_ATS.BLL.Services.Interfaces;
using Smart_ATS.Core.Parsing;
using Smart_ATS.DAL.Contexts;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Repositories.Classes;
using Smart_ATS.DAL.Repositories.Implementations;
using Smart_ATS.DAL.Repositories.Interfaces;

namespace Smart_ATS.PL
{

    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<AppDBContext>(options =>
            {
                var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
                options.UseSqlServer(connectionString, sql =>
                    sql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null));
            });

            builder.Services.AddScoped<IJobRepository, JobRepository>();
            builder.Services.AddScoped<IApplicationRepository, ApplicationRepository>();
            builder.Services.AddScoped<ICandidateCvRepository, CandidateCvRepository>();
            builder.Services.AddScoped<ISkillRepository, SkillRepository>();

            builder.Services.AddSingleton<Smart_ATS.Core.Matcing.IMatchingEngine, Smart_ATS.Core.Matcing.MatchingEngine>();
            builder.Services.AddSingleton<ICvParser, CvParser>();
            builder.Services.AddScoped<IJobService, JobService>();
            builder.Services.AddScoped<IApplicationService, ApplicationService>();
            builder.Services.AddScoped<IMatchingEngine, WeightedMatchingEngine>();
            builder.Services.AddScoped<IMatchResultService, MatchResultService>();
            builder.Services.AddScoped<ICvParsingService, CvParsingService>();
            builder.Services.AddScoped<ISkillExtractionService, SkillExtractionService>();
            var cvPath = builder.Configuration["CvStoragePath"]
                ?? Path.Combine(builder.Environment.ContentRootPath, "App_Data", "cvs");
            Directory.CreateDirectory(cvPath);

            builder.Services.AddScoped<ICandidateCvService>(services => new CandidateCvService(
                services.GetRequiredService<ICandidateCvRepository>(),
                services.GetRequiredService<ISkillRepository>(),
                services.GetRequiredService<ICvParsingService>(),
                cvPath));

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 6;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
            })
                .AddEntityFrameworkStores<AppDBContext>();
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";
            });

            var app = builder.Build();
            using (var scope = app.Services.CreateScope())  //DBSeeder
                await DbInitializer.InitializeAsync(scope.ServiceProvider);

            if (!app.Environment.IsDevelopment())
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

            await app.RunAsync();
        }
    }
}