using Microsoft.EntityFrameworkCore;
using Smart_ATS.DAL.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Smart_ATS.DAL.Configrations
{
    internal class JobConfigration : IEntityTypeConfiguration<Job>
    {
        public void Configure(EntityTypeBuilder<Job> builder)
        {
            builder.ToTable("Job");

            builder.HasKey(x => x.Id);

            builder.HasOne(j => j.Recruiter)
                .WithMany()
                .HasForeignKey(j => j.RecruiterId)
                .OnDelete(DeleteBehavior.Restrict);
        
        }
    }
}
