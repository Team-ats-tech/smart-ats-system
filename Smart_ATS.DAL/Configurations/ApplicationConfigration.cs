using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_ATS.DAL.Entities;

namespace Smart_ATS.DAL.Configuration
{
    internal class ApplicationConfigration : IEntityTypeConfiguration<Application>
    {

        public void Configure(EntityTypeBuilder<Application> builder)
        {
            builder.HasIndex(a => new { a.CandidateId, a.JobId }).IsUnique(); // a candidate can apply to a job only once   BR-02: one application per job

            builder.HasOne(a => a.Candidate)
                .WithMany(c => c.Applications)
                .HasForeignKey(a => a.CandidateId)
                .OnDelete(DeleteBehavior.Restrict); // relation #3
           
            builder.HasOne(a => a.Job)
                .WithMany(j => j.Applications)
                .HasForeignKey(a => a.JobId)
                .OnDelete(DeleteBehavior.Restrict); // relation #4
        }
    }
}
