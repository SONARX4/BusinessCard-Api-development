using BusinessCardAPI.Data;
using System.Linq.Expressions;

namespace BusinessCardAPI.Services.Repositories
{
    public interface IRepository
    {
        // Existing methods
        Task<int> AddAsync<T>(T entity) where T : class;
        Task<int> UpdateAsync<T>(T entity) where T : class;
        Task<int> DeleteAsync<T>(T entity) where T : class;
        Task<IQueryable<T>> GetAsync<T>() where T : class;
        Task<T?> GetAsync<T>(string Id) where T : class;

        // New method to support filtering
        Task<IQueryable<T>> GetAsync<T>(Expression<Func<T, bool>> predicate) where T : class;
    }

}

