using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Smart_ATS.DAL.Entities;

namespace Smart_ATS.DAL.Contexts
{
    public class AppDBContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<CandidateProfile> CandidateProfiles => Set<CandidateProfile>();
        public DbSet<Job> Jobs => Set<Job>();
        public DbSet<JobSkill> JobSkills => Set<JobSkill>();
        public DbSet<Application> Applications => Set<Application>();
        public DbSet<ApplicationStatusHistory> ApplicationStatusHistories => Set<ApplicationStatusHistory>();
        public DbSet<Skill> Skills => Set<Skill>();
        public DbSet<ErrorViewModel> ErrorViewModel => Set<ErrorViewModel>();
        public DbSet<MatchResult> MatchResults => Set<MatchResult>();
        public DbSet<ApplicationUser> ApplicationUsers => Set<ApplicationUser>();
        public DbSet<IdentityRole> IdentityRoles => Set<IdentityRole>();
        public DbSet<IdentityUserRole<string>> IdentityUserRoles => Set<IdentityUserRole<string>>();
        public DbSet<IdentityUserClaim<string>> IdentityUserClaims => Set<IdentityUserClaim<string>>();
        public DbSet<IdentityUserLogin<string>> IdentityUserLogins => Set<IdentityUserLogin<string>>();
        public DbSet<IdentityRoleClaim<string>> IdentityRoleClaims => Set<IdentityRoleClaim<string>>();
        public DbSet<IdentityUserToken<string>> IdentityUserTokens => Set<IdentityUserToken<string>>();
        public DbSet<IdentityUser> IdentityUsers => Set<IdentityUser>();

        protected AppDBContext()
        {
        }

        public AppDBContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDBContext).Assembly);
        }


    }
}
