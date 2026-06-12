using Abp.AspNetCore.Mvc.Authorization;
using MEFOBASE.Authorization;
using MEFOBASE.Storage;
using Abp.BackgroundJobs;

namespace MEFOBASE.Web.Controllers
{
    [AbpMvcAuthorize(AppPermissions.Pages_Administration_Users)]
    public class UsersController : UsersControllerBase
    {
        public UsersController(IBinaryObjectManager binaryObjectManager, IBackgroundJobManager backgroundJobManager)
            : base(binaryObjectManager, backgroundJobManager)
        {
        }
    }
}