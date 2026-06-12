using System.Threading.Tasks;
using MEFOBASE.Sessions.Dto;

namespace MEFOBASE.Web.Session
{
    public interface IPerRequestSessionCache
    {
        Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformationsAsync();
    }
}
