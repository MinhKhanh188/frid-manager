using System.Threading.Tasks;
using Abp.Application.Services;
using MEFOBASE.Sessions.Dto;

namespace MEFOBASE.Sessions
{
    public interface ISessionAppService : IApplicationService
    {
        Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations();

        Task<UpdateUserSignInTokenOutput> UpdateUserSignInToken();
    }
}
