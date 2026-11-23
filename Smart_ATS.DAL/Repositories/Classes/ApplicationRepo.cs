using Smart_ATS.DAL.Contexts;
using Smart_ATS.DAL.Models;
using Smart_ATS.DAL.Repositories.Interfaces;

namespace Smart_ATS.DAL.Repositories.Classes
{

    public class ApplicationRepo : GenericRepository<Application>, IApplicationRepo
    {
        public ApplicationRepo(AppDBContext _context) : base(_context)
        {
        }
    }
}
