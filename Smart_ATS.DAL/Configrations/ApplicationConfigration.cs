using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_ATS.DAL.Entities;

namespace Smart_ATS.DAL.Configrations
{
    internal class ApplicationConfigration : IEntityTypeConfiguration<Application>
    {

        public void Configure(EntityTypeBuilder<Application> builder)
        {
            builder.ToTable("Application");

            builder.HasKey(x => x.Id);

            builder.HasOne(a => a.Job)
                .WithMany(j => j.Applications)
                .HasForeignKey(a => a.JobId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(a => a.CandidateProfile)
                .WithMany(cp => cp.Applications)
                .HasForeignKey(a => a.CandidateProfileId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.MatchResult)
                .WithOne(mr => mr.Application)
                .HasForeignKey<MatchResult>(mr => mr.ApplicationId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
