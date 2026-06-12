using System.Threading.Tasks;
using Abp.Webhooks;

namespace MEFOBASE.WebHooks
{
    public interface IWebhookEventAppService
    {
        Task<WebhookEvent> Get(string id);
    }
}
