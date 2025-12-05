using System.ComponentModel.DataAnnotations.Schema;
using ITBOOSTUP.USM.Domain.Common.Interface;

namespace ITBOOSTUP.USM.Domain.Common
{
    public abstract class BaseEntity : IEntity
    {
        public virtual int Id { get; set; }
        private readonly List<BaseEntity> _domainEvents = new();
        [NotMapped]
        public IReadOnlyCollection<BaseEvent> DomainEvents => _domainEvents.AsReadOnly();
        public void AddDomainEvents(BaseEvent domainEvent) => _domainEvents.Add(domainEvent);
        public void RemoveDomainEvent(BaseEvent domainEvent) => _domainEvents.Remove(domainEvent);
        public void ClearDomainEvent()=> _domainEvents.Clear();
    }
}
