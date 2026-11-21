using Smart_ATS.DAL.Contexts;
using Smart_ATS.DAL.Models;


namespace Smart_ATS.DAL.Repositories.Classes
{

    public class ApplicationRepo : GenericRepository<Application>
    {
        public ApplicationRepo(AppDBContext _context) : base(_context)
        {
        }
    }
}
