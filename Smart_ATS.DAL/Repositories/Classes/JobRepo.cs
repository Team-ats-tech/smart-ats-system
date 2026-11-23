using Smart_ATS.DAL.Contexts;
using Smart_ATS.DAL.Models;
using Smart_ATS.DAL.Repositories.Interfaces;


namespace Smart_ATS.DAL.Repositories.Classes
{
    public class JobRepo : GenericRepository<Job>, IJobRepo
    {
        public JobRepo(AppDBContext _context) : base(_context)
        {
        }
    }
}

        