//using Smart_ATS.ِCore.Models;
using Smart_ATS.Core.Models;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;
//using Smart_ATS.DAL.Enums.EducationLevel;
using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.BLL.ViewModel.Cards
{
    public sealed class RecruiterApplicationCardViewModel
    {
        public int Id { get; init; }
        public string CandidateName { get; init; } = string.Empty;
        public ApplicationStage Status { get; init; }
        public int MatchScore { get; init; }
        public DateTime SubmittedAt { get; init; }
    }
}
