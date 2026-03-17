
namespace RestorantApi.Repositories
{
    public interface IRepository<T> where T : class
    {
        // Queryable (filtering, include, pagination üçün)
        IQueryable<T> Query();

        // Basic CRUD
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);

        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);

        // SaveChanges
        Task<int> SaveChangesAsync();
    }
}
