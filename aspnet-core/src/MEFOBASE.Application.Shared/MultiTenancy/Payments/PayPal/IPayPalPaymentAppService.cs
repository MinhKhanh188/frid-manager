using System.Threading.Tasks;
using Abp.Application.Services;
using MEFOBASE.MultiTenancy.Payments.PayPal.Dto;

namespace MEFOBASE.MultiTenancy.Payments.PayPal
{
    public interface IPayPalPaymentAppService : IApplicationService
    {
        Task ConfirmPayment(long paymentId, string paypalOrderId);

        PayPalConfigurationDto GetConfiguration();
    }
}
