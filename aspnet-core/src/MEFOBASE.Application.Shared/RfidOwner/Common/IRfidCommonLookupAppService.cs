using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services;
using MEFOBASE.RfidOwner.Common.Dto;

namespace MEFOBASE.RfidOwner.Common
{
    public interface IRfidCommonLookupAppService : IApplicationService
    {
        Task<List<OrganizationLookupDto>> GetAllOrganizationsAsync();
        Task<List<OrganizationLookupDto>> GetAllProvidersAsync();
        Task<List<OrganizationLookupDto>> GetAllAgencyAsync();
        Task<List<OrganizationLookupDto>> GetAllMainWareHouseAndAgencyAsync();
        Task<List<GoodsGroupLookupDto>> GetAllGoodsGroupsAsync();
        Task<List<GoodsLookupDto>> GetAllGoodsAsync();
        Task<List<DomainValueLookupDto>> GetDomainValuesByTypeAsync(string domainType);
    }
}
