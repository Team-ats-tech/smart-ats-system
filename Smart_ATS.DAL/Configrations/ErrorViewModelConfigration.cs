using Microsoft.EntityFrameworkCore;
using Smart_ATS.DAL.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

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
