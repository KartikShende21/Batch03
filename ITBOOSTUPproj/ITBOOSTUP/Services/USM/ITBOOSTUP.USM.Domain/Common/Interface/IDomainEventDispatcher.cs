namespace ITBOOSTUP.USM.Domain.Common.Interface
{
    internal interface IDomainEventDispatcher
    {
        Task DispatchAndCleaEvent(IEnumerable<BaseEntity> entityWithEvents);
    }
}
