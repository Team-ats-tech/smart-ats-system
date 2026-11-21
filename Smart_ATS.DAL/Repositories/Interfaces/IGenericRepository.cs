
namespace Smart_ATS.DAL.Repositories.Interfaces
{
    internal interface IGenericRepository<T> where T : class
    {
        List<T> GetAll();
        T? GetById(int id);
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        void Save();
    }
}
