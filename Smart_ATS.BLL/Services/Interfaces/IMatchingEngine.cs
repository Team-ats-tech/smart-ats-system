using Smart_ATS.Core.Models;
using Smart_ATS.DAL.Entities;

namespace Smart_ATS.BLL.Services.Interfaces
{

    public interface IMatchingEngine
    {
        MatchResult Calculate(Job job, CvProfile candidate);
    }
}