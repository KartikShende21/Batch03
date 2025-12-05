using EFCore.BulkExtensions;
using ITBOOSTUP.USM.Application.Interface;
using ITBOOSTUP.USM.Domain;
using Microsoft.EntityFrameworkCore;

namespace ITBOOSTUP.USM.Application.Services
{
    public class GenericRepository <T,TContext> : IGenericRepository<T> 
        where TContext : DbContext
        where T : class, IEntity
    {
        private readonly TContext _dbcontext;
        public GenericRepository( TContext dbcontext) 
        {
            _dbcontext = dbcontext;
        }
        public virtual IQueryable<T> Entites=>_dbcontext.Set<T>();
        public async Task <T> AddAsync(T entity)
        {
            await _dbcontext.Set<T>().AddAsync(entity);
            return entity;
        }
        public async Task<bool> UpdateAsync(T entity)
        {
            T exist = _dbcontext.Set<T>().Find(entity.Id);
            _dbcontext.Entry(exist).CurrentValues.SetValues(entity);

            return true;
        }
        public Task DeleateAsync(T entity)
        {
            _dbcontext.Set<T>().Remove(entity);
            return Task.CompletedTask;
        }
        public async Task<T> GetByIdAsync(int id)
        {
            return await _dbcontext.Set<T>().FindAsync(id);
        }
        public async Task<List<T>> GetAllAsync()
        {
             return await _dbcontext.Set<T>().ToListAsync();
        }

        public async Task BulkInsertAsync(IEnumerable<T> entities)
        {
            await _dbcontext.BulkInsertAsync(entities.ToList());
        }
        public async Task BulkUpdateAsync(IEnumerable<T> entities)
        {
            await _dbcontext.BulkUpdateAsync(entities.ToList());
        }
        public async Task BulkDeleteAsync(IEnumerable<T> entities)
        {
            await _dbcontext.BulkDeleteAsync(entities.ToList());
        }
    }
}
