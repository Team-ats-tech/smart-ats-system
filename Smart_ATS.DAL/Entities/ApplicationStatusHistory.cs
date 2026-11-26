using Smart_ATS.DAL.Enums;
using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.DAL.Entities
{
    public class ApplicationStatusHistory
    {
        protected int counter = 1;
        protected ApplicationStatusHistory()
        {
            Id = counter++;
        }
        public int Id { get; }

        public int ApplicationId { get; set; }
        public Application Application { get; set; } = null!;

        public ApplicationStatus Status { get; set; }

        public DateTime ChangedDate { get; set; } = DateTime.UtcNow;

        [StringLength(500)]
        public string? Note { get; set; }
    }
}

