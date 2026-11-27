using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_ATS.DAL.Entities;

namespace Smart_ATS.DAL.Configurations
{
    internal class ApplicationUserConfigration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.ToTable("ApplicationUser");

            builder.Property(au => au.Email)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(au => au.PhoneNumber)
                .IsRequired()
                .HasMaxLength(15);
        }
    }
}
