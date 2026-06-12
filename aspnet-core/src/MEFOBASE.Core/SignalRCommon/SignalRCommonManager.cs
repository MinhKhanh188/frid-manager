using System;
using System.Linq;
using System.Threading.Tasks;
using Abp;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.MultiTenancy;
using Abp.RealTime;
using Abp.UI;
using MEFOBASE.Authorization.Users;
using MEFOBASE.Friendships;
using MEFOBASE.Friendships.Cache;
using MEFOBASE.SignalR;

namespace MEFOBASE.SignalR
{
    [AbpAuthorize]
    public class SignalRCommonManager : MEFOBASEDomainServiceBase, ISignalRCommonManager
    {
        private readonly IFriendshipManager _friendshipManager;
        private readonly ISignalRCommonCommunicator _signalRCommonCommunicator;
        private readonly IOnlineClientManager<SignalChannel> _onlineClientManager;
        private readonly UserManager _userManager;
        private readonly ITenantCache _tenantCache;
        private readonly IUserFriendsCache _userFriendsCache;
        private readonly IUserEmailer _userEmailer;
        private readonly IUnitOfWorkManager _unitOfWorkManager;

        public SignalRCommonManager(
            IFriendshipManager friendshipManager,
            ISignalRCommonCommunicator signalRCommonCommunicator,
            IOnlineClientManager<SignalChannel> onlineClientManager,
            UserManager userManager,
            ITenantCache tenantCache,
            IUserFriendsCache userFriendsCache,
            IUserEmailer userEmailer,
            IUnitOfWorkManager unitOfWorkManager)
        {
            _friendshipManager = friendshipManager;
            _signalRCommonCommunicator = signalRCommonCommunicator;
            _onlineClientManager = onlineClientManager;
            _userManager = userManager;
            _tenantCache = tenantCache;
            _userFriendsCache = userFriendsCache;
            _userEmailer = userEmailer;
            _unitOfWorkManager = unitOfWorkManager;
        }

        public async Task SendMessageAsync(UserIdentifier sender, UserIdentifier receiver, string message, string senderTenancyName, string senderUserName, Guid? senderProfilePictureId)
        {

            var friendshipState = (await _friendshipManager.GetFriendshipOrNullAsync(sender, receiver))?.State;
            if (friendshipState == FriendshipState.Blocked)
            {
                throw new UserFriendlyException(L("UserIsBlocked"));
            }

            var sharedMessageId = Guid.NewGuid();

            await _signalRCommonCommunicator.SendMessageToClient(_onlineClientManager.GetAllByUserId(receiver), message);
        }
    }
}
