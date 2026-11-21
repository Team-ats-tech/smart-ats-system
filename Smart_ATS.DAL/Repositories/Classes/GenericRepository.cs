using Smart_ATS.DAL.Repositories.Interfaces;
using Smart_ATS.DAL.Contexts;

namespace Smart_ATS.DAL.Repositories.Classes
{
    public abstract class GenericRepository<T> : IDisposable, IGenericRepository<T> where T : class
    {
        protected readonly AppDBContext context;

        public GenericRepository(AppDBContext _context)
        {
            context = _context;
        }

        public void Add(T entity)
        {
            context.Set<T>().Add(entity);
        }

        public void Delete(T entity)
        {
            context.Set<T>().Remove(entity);
        }

        public List<T> GetAll()
        {
            return context.Set<T>().ToList();
        }

        public T? GetById(int id)
        {
            return context.Set<T>().Find(id);
        }

        public void Save()
        {
            context.SaveChanges();
        }

        public void Update(T entity)
        {
            context.Set<T>().Update(entity);
        }

        public void Dispose()
        {
            context.Dispose();
        }
    }
}
