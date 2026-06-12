using System.Threading.Tasks;
using CCTV.ApiClient.Models;

namespace CCTV.Services.Account
{
    public interface IAccountService
    {
        AbpAuthenticateModel AbpAuthenticateModel { get; set; }

        AbpAuthenticateResultModel AuthenticateResultModel { get; set; }

        Task LoginUserAsync();

        Task LogoutAsync();
    }
}
