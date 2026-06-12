using System.Collections.Generic;
using System.Threading.Tasks;
using Abp;
using Abp.Dependency;
using Abp.ObjectMapping;
using Abp.RealTime;
using Abp.UI;
using Castle.Core.Logging;
using MEFOBASE.SignalR;
using MEFOBASE.Web.SignalR;
using Microsoft.AspNetCore.SignalR;

namespace MEFOBASE.Web.SignalR
{
    public class SignalRCommonCommunicator : ISignalRCommonCommunicator, ITransientDependency
    {
        /// <summary>
        /// Reference to the logger.
        /// </summary>
        public ILogger Logger { get; set; }

        private readonly IObjectMapper _objectMapper;

        private readonly IHubContext<SignalRCommonHub> _signalRCommonHub;

        public SignalRCommonCommunicator(
            IObjectMapper objectMapper,
            IHubContext<SignalRCommonHub> signalRCommonHub)
        {
            _objectMapper = objectMapper;
            _signalRCommonHub = signalRCommonHub;
            Logger = NullLogger.Instance;
        }
        public async Task SendMessageToClient(IReadOnlyList<IOnlineClient> clients, string message)
        {
            foreach (var client in clients)
            {
                var signalRClient = GetSignalRClientOrNull(client);
                if (signalRClient == null)
                {
                    return;
                }

                await signalRClient.SendAsync("getSignalRCommon", _objectMapper.Map<string>(message));
            }
        }
        private IClientProxy GetSignalRClientOrNull(IOnlineClient client)
        {
            var signalRClient = _signalRCommonHub.Clients.Client(client.ConnectionId);
            if (signalRClient == null)
            {
                Logger.Debug("Can not get signalRCommon user " + client.UserId + " from SignalR hub!");
                return null;
            }

            return signalRClient;
        }

        public async Task SendMessageToClientReceiverAIDataAsync(object message)
        {
            await _signalRCommonHub.Clients.All.SendAsync("ReceiverAIData", message);
        }

        public async Task SendAnalysisResult(object message)
        {
            await _signalRCommonHub.Clients.All.SendAsync("AnalyzeResult", message);
        }
    }
}