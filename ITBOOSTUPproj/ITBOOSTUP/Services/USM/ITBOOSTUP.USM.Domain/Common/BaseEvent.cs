using MediatR;

namespace ITBOOSTUP.USM.Domain.Common
{
    public abstract class BaseEvent : INotification
    {
        public DateTime DataOccured { get; protected set; }= DateTime.UtcNow;
    }
}
