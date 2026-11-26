using Smart_ATS.DAL.Contexts;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Repositories.Interfaces;

namespace Smart_ATS.DAL.Repositories.Classes
{
    public class ApplicationStatusHistoryRepo : GenericRepository<ApplicationStatusHistory>, IApplicationStatusHistoryRepo
    {
        public ApplicationStatusHistoryRepo(AppDBContext _context) : base(_context)
        {
        }
    }
}
