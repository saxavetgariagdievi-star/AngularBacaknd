using Microsoft.EntityFrameworkCore;
using RestorantApi.Data;

namespace RestorantApi.Repositories
{
    public class EFRepository<T> : IRepository<T> where T : class
    {
        private readonly RestorantDbContext _context;

        public EFRepository(RestorantDbContext context)
        {
            _context = context;
        }

        // IQueryable (Flexible Querying)
        public IQueryable<T> Query()
        {
            return _context.Set<T>().AsQueryable();
        }

        // Get All
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _context.Set<T>().ToListAsync();
        }

        // Get By Id
        public async Task<T?> GetByIdAsync(int id)
        {
            return await _context.Set<T>().FindAsync(id);
        }

        // Add
        public async Task AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
        }

        // Update
        public void Update(T entity)
        {
            _context.Set<T>().Update(entity);
        }

        // Delete
        public void Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
        }

        // SaveChanges
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}