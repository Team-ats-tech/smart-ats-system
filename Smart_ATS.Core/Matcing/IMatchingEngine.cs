using Smart_ATS.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_ATS.Core.Matcing
{
    public interface IMatchingEngine
    {
        /// <summary>
        /// Deterministic (FR-MATCH-02):JobCriteria + CvProfile  give  the same
        /// MatchResult. Pure computation — no I/O, no randomness (FR-MATCH-05).
        /// </summary>
        MatchResult Calculate(JobCriteria job, CvProfile cv);

    }
}
