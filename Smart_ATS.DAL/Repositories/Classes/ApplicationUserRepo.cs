using Smart_ATS.DAL.Contexts;
using Smart_ATS.DAL.Models;



namespace Smart_ATS.DAL.Repositories.Classes
{
    public class ApplicationUserRepo : GenericRepository<ApplicationUser>
    {
        public ApplicationUserRepo(AppDBContext _context) : base(_context)
        {
        }
    }
}
