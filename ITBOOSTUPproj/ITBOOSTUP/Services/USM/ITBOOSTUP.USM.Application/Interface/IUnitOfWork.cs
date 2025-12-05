

using ITBOOSTUP.USM.Domain;
using ITBOOSTUP.USM.Domain.Common.Interface;

namespace ITBOOSTUP.USM.Application.Interface
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository <T> Repository <T> () where T : class , IEntity;
        Task<int> Save();
        Task Roolback();

      
    }
}
