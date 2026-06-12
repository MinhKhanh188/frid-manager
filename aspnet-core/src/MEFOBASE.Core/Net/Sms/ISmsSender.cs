using System.Threading.Tasks;

namespace MEFOBASE.Net.Sms
{
    public interface ISmsSender
    {
        Task SendAsync(string number, string message);
    }
}