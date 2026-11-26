using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_ATS.DAL.Entities;
namespace Smart_ATS.DAL.Configrations
{
    internal class SkillConfigration : IEntityTypeConfiguration<Skill>
    {
        public void Configure(EntityTypeBuilder<Skill> builder)
        {
            builder.ToTable("Skill");

            builder.HasKey(x => x.Id);

            builder.HasIndex(s => s.Name)
                .IsUnique();

        }   
    }
}
