using System.Threading.Tasks;

namespace MEFOBASE.RabbitMQ
{
    public interface IRabbitProducer
    {
        void Send(string queue, string message);
    }
}
