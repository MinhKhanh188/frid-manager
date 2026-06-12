using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MEFOBASE.RfidOwner.MasterData.Dto;

namespace MEFOBASE.RfidOwner.MasterData
{
    public interface IStaffAppService : IApplicationService
    {
        Task<PagedResultDto<StaffListDto>> GetPagedStaffs(GetStaffsInput input);
        Task<StaffDetailDto> GetStaffDetail(long id);
        Task<long> CreateStaff(CreateOrUpdateStaffInput input);
        Task UpdateStaff(CreateOrUpdateStaffInput input);
        Task DeactivateStaff(long id);
    }
}
