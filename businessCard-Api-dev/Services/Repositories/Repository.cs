using BusinessCardAPI.Data;
using System.Linq.Expressions;

namespace BusinessCardAPI.Services.Repositories
{
    public class Repository : IRepository
    {
        public ApplicationDbContext _ctx { get; private set; }
        public Repository(ApplicationDbContext ctx)
        {
            _ctx = ctx;
        }

        // Existing methods
        public async Task<int> AddAsync<T>(T entity) where T : class
        {
            await _ctx.Set<T>().AddAsync(entity);
            return await _ctx.SaveChangesAsync();
        }

        public async Task<int> DeleteAsync<T>(T entity) where T : class
        {
            _ctx.Set<T>().Remove(entity);
            return await _ctx.SaveChangesAsync();
        }

        public async Task<IQueryable<T>> GetAsync<T>() where T : class
        {
            return _ctx.Set<T>().AsQueryable();
        }

        public async Task<T?> GetAsync<T>(string id) where T : class
        {
            return await _ctx.Set<T>().FindAsync(id);
        }

        public async Task<int> UpdateAsync<T>(T entity) where T : class
        {
            _ctx.Set<T>().Update(entity);
            return await _ctx.SaveChangesAsync();
        }

        // Implementation of the new method
        public async Task<IQueryable<T>> GetAsync<T>(Expression<Func<T, bool>> predicate) where T : class
        {
            return _ctx.Set<T>().Where(predicate);
        }
    }
}
