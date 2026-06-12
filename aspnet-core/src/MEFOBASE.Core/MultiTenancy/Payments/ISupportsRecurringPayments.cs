using Abp.Events.Bus.Handlers;

namespace MEFOBASE.MultiTenancy.Payments
{
    public interface ISupportsRecurringPayments :
        IEventHandler<RecurringPaymentsDisabledEventData>,
        IEventHandler<RecurringPaymentsEnabledEventData>,
        IEventHandler<TenantEditionChangedEventData>
    {

    }
}
