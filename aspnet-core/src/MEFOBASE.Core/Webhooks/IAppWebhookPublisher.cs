using System.Threading.Tasks;
using MEFOBASE.Authorization.Users;

namespace MEFOBASE.WebHooks
{
    public interface IAppWebhookPublisher
    {
        Task PublishTestWebhook();
    }
}
