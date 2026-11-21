using Smart_ATS.DAL.Contexts;
using Smart_ATS.DAL.Models;


namespace Smart_ATS.DAL.Repositories.Classes
{
    public class JobRepo : GenericRepository<Job>
    {
        public JobRepo(AppDBContext _context) : base(_context)
        {
        }
    }
}

        