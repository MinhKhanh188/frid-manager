using System.Threading.Tasks;
namespace MEFOBASE.Web.ReceiverAIData;
public interface IReceiverAIService
{
    Task ProcessReceiverAIDataAsync(string body);

}
