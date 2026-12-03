namespace Smart_ATS.DAL.Enums
{


    // Detected = found by the parser in the CV text and counts from the match score.
    // Declared = added manually by the candidate, never counts from the score (BR-07 / FR-PARSE-08).

    public enum CvSkillSource
    {
        Detected = 0,
        Declared = 1
    }
}