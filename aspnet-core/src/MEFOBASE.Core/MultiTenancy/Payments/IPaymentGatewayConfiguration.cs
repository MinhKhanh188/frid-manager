using Abp.Dependency;

namespace MEFOBASE.MultiTenancy.Payments
{
    public interface IPaymentGatewayConfiguration : ITransientDependency
    {
        bool IsActive { get; }

        bool SupportsRecurringPayments { get; }

        SubscriptionPaymentGatewayType GatewayType { get; }
    }
}
