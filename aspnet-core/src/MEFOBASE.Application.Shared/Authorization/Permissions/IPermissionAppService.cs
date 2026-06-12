using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MEFOBASE.Authorization.Permissions.Dto;

namespace MEFOBASE.Authorization.Permissions
{
    public interface IPermissionAppService : IApplicationService
    {
        ListResultDto<FlatPermissionWithLevelDto> GetAllPermissions();
    }
}
