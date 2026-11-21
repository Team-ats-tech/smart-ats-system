using Smart_ATS.DAL.Contexts;
using Smart_ATS.DAL.Models;

namespace Smart_ATS.DAL.Repositories.Classes
{
    public class ApplicationStatusHistoryRepo : GenericRepository<ApplicationStatusHistory>
    {
        public ApplicationStatusHistoryRepo(AppDBContext _context) : base(_context)
        {
        }
    }
}
