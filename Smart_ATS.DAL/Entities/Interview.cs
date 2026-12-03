using Smart_ATS.DAL.Enums;
using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.DAL.Entities
{
    public class Interview
    {
        public int Id { get; set; }

        public int ApplicationId { get; set; }
        public Application Application { get; set; } = null!;

        public DateTime ScheduledAt { get; set; }
        public InterviewMode Mode { get; set; }

        // (InPerson) or(Remote)
        public string LocationOrLink { get; set; } = string.Empty;
    }
}
