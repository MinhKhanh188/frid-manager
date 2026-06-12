using Abp.AspNetCore.Mvc.Authorization;
using MEFOBASE.Authorization.Users.Profile;
using MEFOBASE.Graphics;
using MEFOBASE.Storage;

namespace MEFOBASE.Web.Controllers
{
    [AbpMvcAuthorize]
    public class ProfileController : ProfileControllerBase
    {
        public ProfileController(
            ITempFileCacheManager tempFileCacheManager,
            IProfileAppService profileAppService,
            IImageFormatValidator imageFormatValidator) :
            base(tempFileCacheManager, profileAppService, imageFormatValidator)
        {
        }
    }
}