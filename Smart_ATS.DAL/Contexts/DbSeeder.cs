using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Smart_ATS.DAL.Entities;

namespace Smart_ATS.DAL.Contexts
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<AppDBContext>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();


            await context.Database.MigrateAsync();

            // Roles
            string[] roles = { "Recruiter", "Candidate", "Admin" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Demo admin
            await CreateUserIfNotExists(userManager, "admin@sats.com", "Admin@123", "Demo Admin", "Admin");
            // Demo recruiter
            await CreateUserIfNotExists(userManager, "recruiter@sats.com", "Recruiter@123", "Demo Recruiter", "Recruiter");
            // Demo candidate
            var candidate = await CreateUserIfNotExists(userManager, "candidate@sats.com", "Candidate@123", "Demo Candidate", "Candidate");

            if (candidate != null && !await context.CandidateProfiles.AnyAsync(cp => cp.UserId == candidate.Id))
            {
                context.CandidateProfiles.Add(new CandidateProfile
                {
                    UserId = candidate.Id,
                    Headline = "Software Developer",
                    YearsOfExperience = 2
                });
                await context.SaveChangesAsync();
            }

            // Skill dictionary with aliases
            if (!await context.Skills.AnyAsync())
            {
                var skills = new List<Skill>
                {
                    new Skill { Name = "C#", Aliases = "csharp,c sharp,c#" },
                    new Skill { Name = "ASP.NET Core", Aliases = "asp.net,asp.net core,aspnet,dotnet core" },
                    new Skill { Name = "Entity Framework Core", Aliases = "ef core,entity framework,entity framework core,efcore" },
                    new Skill { Name = "SQL Server", Aliases = "sql server,mssql,ms sql,t-sql,tsql" },
                    new Skill { Name = "JavaScript", Aliases = "javascript,js,ecmascript" },
                    new Skill { Name = "TypeScript", Aliases = "typescript,ts" },
                    new Skill { Name = "HTML", Aliases = "html,html5" },
                    new Skill { Name = "CSS", Aliases = "css,css3" },
                    new Skill { Name = "Bootstrap", Aliases = "bootstrap" },
                    new Skill { Name = "React", Aliases = "react,reactjs,react.js" },
                    new Skill { Name = "Angular", Aliases = "angular,angularjs" },
                    new Skill { Name = "Python", Aliases = "python" },
                    new Skill { Name = "Java", Aliases = "java" },
                    new Skill { Name = "LINQ", Aliases = "linq" },
                    new Skill { Name = "MVC", Aliases = "mvc,asp.net mvc,model-view-controller" },
                    new Skill { Name = "Web API", Aliases = "web api,webapi,rest api,restful,rest" },
                    new Skill { Name = "Git", Aliases = "git,github,gitlab,version control" },
                    new Skill { Name = "Docker", Aliases = "docker,container,containers,containerization" },
                    new Skill { Name = "Azure", Aliases = "azure,microsoft azure" },
                    new Skill { Name = "Unit Testing", Aliases = "unit testing,xunit,nunit,mstest,unit test" },
                    new Skill { Name = "jQuery", Aliases = "jquery" },
                    new Skill { Name = "Node.js", Aliases = "node,nodejs,node.js" },
                    new Skill { Name = "Machine Learning", Aliases = "machine learning,ml" },
                    new Skill { Name = "Agile", Aliases = "agile,scrum,kanban" },
                    new Skill { Name = "OOP", Aliases = "oop,object oriented,object-oriented,object oriented programming" }
                };
                context.Skills.AddRange(skills);
                await context.SaveChangesAsync();
            }
        }

        private static async Task<ApplicationUser?> CreateUserIfNotExists(
            UserManager<ApplicationUser> userManager, string email, string password, string fullName, string role)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    FullName = fullName
                };
                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    return null;
                }
            }

            if (!await userManager.IsInRoleAsync(user, role))
            {
                await userManager.AddToRoleAsync(user, role);
            }

            return user;
        }
    }
}
