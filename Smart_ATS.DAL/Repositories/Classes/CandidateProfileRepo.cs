using Smart_ATS.DAL.Contexts;
using Smart_ATS.DAL.Models;



namespace Smart_ATS.DAL.Repositories.Classes
{
    public class CandidateProfileRepo : GenericRepository<CandidateProfile>
    {
        public CandidateProfileRepo(AppDBContext _context) : base(_context)
        {
        }
    }
}
