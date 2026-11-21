using Smart_ATS.DAL.Contexts;
using Smart_ATS.DAL.Models;


namespace Smart_ATS.DAL.Repositories.Classes
{
    public class MatchResultRepo : GenericRepository<MatchResult>
    {
        public MatchResultRepo(AppDBContext _context) : base(_context)
        {
        }
    }
}
