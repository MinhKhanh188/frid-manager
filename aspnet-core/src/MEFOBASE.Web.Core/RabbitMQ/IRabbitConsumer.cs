using System.Threading.Tasks;

namespace MEFOBASE.Web.RabbitMQ
{
    public interface IRabbitConsumer
    {
        Task ReadMessagesAsync();
    }
}
