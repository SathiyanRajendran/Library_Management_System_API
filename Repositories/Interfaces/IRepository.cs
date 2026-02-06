using Library_Management_System.Models;
using System.Linq.Expressions;

namespace Library_Management_System.Repositories.Interfaces
{
    public interface IRepository<T> where T : class
    {

        Task<T> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);

        // ✅ REQUIRED for pagination, filtering, sorting
        IQueryable<T> Query();
        Task<T?> FindAsync(Expression<Func<T, bool>> predicate);
        
    }

}
