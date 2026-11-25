using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Smart_ATS.DAL.Models;

namespace Smart_ATS.DAL.Contexts
{
    public class AppDBContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
    {
        public DbSet<CandidateProfile> CandidateProfiles => Set<CandidateProfile>();
        public DbSet<Job> Jobs => Set<Job>();
        public DbSet<JobSkill> JobSkills => Set<JobSkill>();
        public DbSet<Application> Applications => Set<Application>();
        public DbSet<ApplicationStatusHistory> ApplicationStatusHistories => Set<ApplicationStatusHistory>();
        public DbSet<Skill> Skills => Set<Skill>();
        public DbSet<ErrorViewModel> ErrorViewModel => Set<ErrorViewModel>();
        public DbSet<MatchResult> MatchResults => Set<MatchResult>();



        protected AppDBContext()
        {
        }

        public AppDBContext(DbContextOptions options) : base(options)
        {
        }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    if (!optionsBuilder.IsConfigured)
        //    {
        //        optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=Smart_ATS;Trusted_Connection=true;MultipleActiveResultSets=true;trust server certificate=true;");
        //    }
        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDBContext).Assembly);
        }


    }
}
