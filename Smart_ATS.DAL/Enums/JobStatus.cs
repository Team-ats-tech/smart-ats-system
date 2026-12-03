namespace Smart_ATS.DAL.Enums
{

    //Job lifecycle states (FR-JOB-04). Only Open jobs are visible to candidates
    public enum JobStatus
    {
        Draft = 0,
        Open = 1,
        Closed = 2,
        Archived = 3
    }
}