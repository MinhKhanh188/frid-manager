using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MEFOBASE.RfidOwner.MasterData.Dto;

namespace MEFOBASE.RfidOwner.MasterData
{
    public interface IDomainValueAppService : IApplicationService
    {
        Task<PagedResultDto<DomainValueListDto>> GetPagedDomainValues(GetDomainValuesInput input);
        Task<long> CreateDomainValue(CreateOrUpdateDomainValueInput input);
        Task UpdateDomainValue(CreateOrUpdateDomainValueInput input);
        Task DeactivateDomainValue(long id);
    }
}
