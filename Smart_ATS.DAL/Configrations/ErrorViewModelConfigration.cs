using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Smart_ATS.DAL.Entities;

namespace Smart_ATS.DAL.Configrations
{
    internal class ErrorViewModelConfigration : IEntityTypeConfiguration<ErrorViewModel>
    {
        public void Configure(EntityTypeBuilder<ErrorViewModel> builder) {

            builder.ToTable("ErrorViewModel");

            builder.HasKey(e => e.RequestId);



        }
    }
}
