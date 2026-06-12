using System.Threading.Tasks;
using Abp.Application.Services;
using MEFOBASE.MultiTenancy.Payments.Dto;
using MEFOBASE.MultiTenancy.Payments.Stripe.Dto;

namespace MEFOBASE.MultiTenancy.Payments.Stripe
{
    public interface IStripePaymentAppService : IApplicationService
    {
        Task ConfirmPayment(StripeConfirmPaymentInput input);

        StripeConfigurationDto GetConfiguration();

        Task<SubscriptionPaymentDto> GetPaymentAsync(StripeGetPaymentInput input);

        Task<string> CreatePaymentSession(StripeCreatePaymentSessionInput input);
    }
}