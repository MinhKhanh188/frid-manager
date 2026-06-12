using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Abp;
using Abp.AspNetCore.SignalR.Hubs;
using Abp.Localization;
using Abp.RealTime;
using Abp.Runtime.Session;
using Abp.UI;
using Castle.Core.Logging;
using Castle.Windsor;
using MEFOBASE.Web.Xss;
using MEFOBASE.SignalR;
using Microsoft.AspNetCore.SignalR;
using Twilio.TwiML.Fax;
using IdentityServer4.Models;
using Tweetinvi.Core.Models.Properties;
using System.Collections.Generic;
using System.Data;
using Abp.Runtime.Caching;
using System.Numerics;
using MEFOBASE.SignalR;

namespace MEFOBASE.Web.SignalR
{
    public class SignalRCommonHub : OnlineClientHubBase
    {
        private readonly ILocalizationManager _localizationManager;
        private readonly IWindsorContainer _windsorContainer;
        private readonly IHtmlSanitizer _htmlSanitizer;
        private readonly ISignalRCommonManager _signalRCommonManager;
        private bool _isCallByRelease;
        private IAbpSession AbpSession { get; }
        private readonly ICacheManager _cacheManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="SignalRCommonHub"/> class.
        /// </summary>
        /// 
        public SignalRCommonHub(
            ILocalizationManager localizationManager,
            IWindsorContainer windsorContainer,
            IOnlineClientManager<SignalChannel> onlineClientManager,
            IOnlineClientInfoProvider clientInfoProvider,
            ISignalRCommonManager signalRCommonManager,
            IHtmlSanitizer htmlSanitizer,
            ICacheManager cacheManager) : base(onlineClientManager, clientInfoProvider)
        {
            _localizationManager = localizationManager;
            _windsorContainer = windsorContainer;
            _htmlSanitizer = htmlSanitizer;
            _signalRCommonManager = signalRCommonManager;

            Logger = NullLogger.Instance;
            AbpSession = NullAbpSession.Instance;
            _cacheManager = cacheManager;
        }
        public override async Task OnConnectedAsync()
        {
            await base.OnConnectedAsync().ConfigureAwait(continueOnCapturedContext: false);
            IOnlineClient onlineClient = CreateClientForCurrentConnection();
            base.Logger.Debug("A client is connected: " + onlineClient);
            OnlineClientManager.Add(onlineClient);
            await Groups.AddToGroupAsync(Context.ConnectionId, onlineClient.UserId.ToString());
        }
        //Tạo định danh
        public async Task SetUserID(string userId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, userId);
            await Clients.All.SendAsync("Connected", userId);
        }

    }
}