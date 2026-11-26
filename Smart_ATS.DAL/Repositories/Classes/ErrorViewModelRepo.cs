using Smart_ATS.DAL.Contexts;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Repositories.Interfaces;


namespace Smart_ATS.DAL.Repositories.Classes
{
    public class ErrorViewModelRepo : GenericRepository<ErrorViewModel>, IErrorViewModelRepo
    {
        public ErrorViewModelRepo(AppDBContext _context) : base(_context)
        {
        }
    }
}
