

using ITBOOSTUP.USM.Domain.Common.Interface;

namespace ITBOOSTUP.USM.Application.Interface
{
    public interface IGenericRepository<T> where T : class, IEntity
    {
        IQueryable<T> Entites { get; }
        Task<T> GetByIdAsync (int id);
        Task<List <T>> GetAllAsync ();  
        Task <T>AddAsync (T entity);
        Task<bool>UpdateAsync (T entity);
        Task  DeleateAsync(T entity); 
        Task BulkInsertAsync(IEnumerable<T> entities); 
        Task BulkUpdateAsync(IEnumerable<T> entities);
        Task BulkDeleteAsync(IEnumerable<T> entities);
    }
}
