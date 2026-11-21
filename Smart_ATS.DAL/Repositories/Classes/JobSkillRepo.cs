using Smart_ATS.DAL.Contexts;
using Smart_ATS.DAL.Models;



namespace Smart_ATS.DAL.Repositories.Classes
{
    public class JobSkillRepo : GenericRepository<JobSkill>
    {
        public JobSkillRepo(AppDBContext _context) : base(_context)
        {
        }
    }
}
