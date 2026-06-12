using System.Collections.Generic;
using System.Threading.Tasks;
using Abp;
using Abp.RealTime;
using MEFOBASE.Friendships;

namespace MEFOBASE.SignalR
{
    public interface ISignalRCommonCommunicator
    {
        Task SendMessageToClient(IReadOnlyList<IOnlineClient> clients, string message);
        Task SendMessageToClientReceiverAIDataAsync(object message);
        Task SendAnalysisResult(object message);
    }
}
