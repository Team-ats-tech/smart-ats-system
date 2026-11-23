using Smart_ATS.DAL.Contexts;
using Smart_ATS.DAL.Models;
using Smart_ATS.DAL.Repositories.Interfaces;


namespace Smart_ATS.DAL.Repositories.Classes
{
    public class JobSkillRepo : GenericRepository<JobSkill>, IJobSkillRepo
    {
        public JobSkillRepo(AppDBContext _context) : base(_context)
        {
        }
    }
}
