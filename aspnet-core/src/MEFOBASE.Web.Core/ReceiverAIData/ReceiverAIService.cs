using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Json;
using Abp.UI;
using MEFOBASE.Configuration;
using MEFOBASE.SignalR;
using Humanizer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
namespace MEFOBASE.Web.ReceiverAIData;

public class ReceiverAIService : IReceiverAIService, ISingletonDependency
{
    private readonly ILogger<ReceiverAIService> _logger;
    private readonly IConfigurationRoot _config;
    private readonly ISignalRCommonCommunicator _SignalRCommonCommunicator;
    private readonly IUnitOfWorkManager _unitOfWorkManager;

    public ReceiverAIService(
        ILogger<ReceiverAIService> logger,
        IAppConfigurationAccessor appConfigurationAccessor,
        ISignalRCommonCommunicator SignalRCommonCommunicator,
        IUnitOfWorkManager unitOfWorkManager
    )
    {
        _logger = logger;
        _config = appConfigurationAccessor.Configuration;
        _SignalRCommonCommunicator = SignalRCommonCommunicator;
        _unitOfWorkManager = unitOfWorkManager;
    }


    public async Task ProcessReceiverAIDataAsync(string input)
    {
        // TODO: Save to databasess
        try
        {
            var ColorConsole = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("ReceiverAIData: " + input);
            Console.ForegroundColor = ColorConsole;
            await _SignalRCommonCommunicator.SendMessageToClientReceiverAIDataAsync(input);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in ProcessReportAsync");
        }
    }

}
