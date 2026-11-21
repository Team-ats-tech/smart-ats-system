using Smart_ATS.DAL.Contexts;
using Smart_ATS.DAL.Models;



namespace Smart_ATS.DAL.Repositories.Classes
{
    public class ErrorViewModelRepo : GenericRepository<ErrorViewModel>
    {
        public ErrorViewModelRepo(AppDBContext _context) : base(_context)
        {
        }
    }
}
