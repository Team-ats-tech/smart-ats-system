using Microsoft.EntityFrameworkCore;
using Smart_ATS.DAL.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Smart_ATS.DAL.Configrations
{
    internal class MatchResultConfigration : IEntityTypeConfiguration<MatchResult>
    {
        public void Configure(EntityTypeBuilder<MatchResult> builder)
        {
            builder.ToTable("MatchResult");

            builder.HasKey(x => x.Id);

        }
    }
}
