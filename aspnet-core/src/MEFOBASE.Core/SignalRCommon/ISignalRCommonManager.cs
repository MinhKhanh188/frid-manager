using System;
using System.Threading.Tasks;
using Abp;
using Abp.Domain.Services;

namespace MEFOBASE.SignalR
{
    public interface ISignalRCommonManager : IDomainService
    {
        Task SendMessageAsync(UserIdentifier sender, UserIdentifier receiver, string message, string senderTenancyName, string senderUserName, Guid? senderProfilePictureId);
    }
}
