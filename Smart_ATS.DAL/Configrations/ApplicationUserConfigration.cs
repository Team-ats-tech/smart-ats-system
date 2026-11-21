using Microsoft.EntityFrameworkCore;
using Smart_ATS.DAL.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Smart_ATS.DAL.Configrations
{
    internal class ApplicationUserConfigration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.ToTable("ApplicationUser");

            builder.HasKey(au => au.Id);

            builder.Property(au => au.Email)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(au => au.PhoneNumber)
                .IsRequired()
                .HasMaxLength(15);
        }
    }
}
