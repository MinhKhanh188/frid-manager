using System.Threading.Tasks;
using Abp.Application.Services;

namespace MEFOBASE.MultiTenancy
{
    public interface ISubscriptionAppService : IApplicationService
    {
        Task DisableRecurringPayments();

        Task EnableRecurringPayments();
    }
}
