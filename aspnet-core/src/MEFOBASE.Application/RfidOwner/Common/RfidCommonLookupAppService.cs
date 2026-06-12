using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Authorization;
using Abp.Web.Models;
using MEFOBASE.Infrastructure.Repositories;
using MEFOBASE.RfidOwner;
using MEFOBASE.RfidOwner.Common.Dto;

namespace MEFOBASE.RfidOwner.Common
{
    [AbpAuthorize]
    public class RfidCommonLookupAppService : MEFOBASEAppServiceBase, IRfidCommonLookupAppService
    {
        private readonly IRfidRepositoryBase<Organization> _organizationRepository;
        private readonly IRfidRepositoryBase<GoodsGroup> _goodsGroupRepository;
        private readonly IRfidRepositoryBase<Goods> _goodsRepository;
        private readonly IRfidRepositoryBase<DomainValue> _domainValueRepository;

        public RfidCommonLookupAppService(
            IRfidRepositoryBase<Organization> organizationRepository,
            IRfidRepositoryBase<GoodsGroup> goodsGroupRepository,
            IRfidRepositoryBase<Goods> goodsRepository,
            IRfidRepositoryBase<DomainValue> domainValueRepository)
        {
            _organizationRepository = organizationRepository;
            _goodsGroupRepository = goodsGroupRepository;
            _goodsRepository = goodsRepository;
            _domainValueRepository = domainValueRepository;
        }

        public async Task<List<OrganizationLookupDto>> GetAllOrganizationsAsync()
        {
            var sql = @"
                SELECT org_id AS Id, org_code AS OrgCode, org_name AS OrgName, 
                       org_type AS OrgType, parent_org_id AS ParentOrgId, code_path AS CodePath
                FROM rfid_owner.organization
                WHERE status = 1
                ORDER BY org_code ASC";

            return await _organizationRepository.ExecuteQueryAsync<OrganizationLookupDto>(sql);
        }

        public async Task<List<OrganizationLookupDto>> GetAllProvidersAsync()
        {
            var sql = @"
                SELECT org_id AS Id, org_code AS OrgCode, org_name AS OrgName, 
                       org_type AS OrgType, parent_org_id AS ParentOrgId, code_path AS CodePath
                FROM rfid_owner.organization
                WHERE status = 1 AND org_type = 1
                ORDER BY org_code ASC";

            return await _organizationRepository.ExecuteQueryAsync<OrganizationLookupDto>(sql);
        }
        public async Task<List<OrganizationLookupDto>> GetAllAgencyAsync()
        {
            var sql = @"
                SELECT org_id AS Id, org_code AS OrgCode, org_name AS OrgName
                FROM rfid_owner.organization
                WHERE status = 1 AND org_type = 2
                ORDER BY org_code ASC";

            return await _organizationRepository.ExecuteQueryAsync<OrganizationLookupDto>(sql);
        }
        public async Task<List<OrganizationLookupDto>> GetAllMainWareHouseAndAgencyAsync()
        {
            var sql = @"
                SELECT org_id AS Id, org_code AS OrgCode, org_name AS OrgName
                FROM rfid_owner.organization
                WHERE status = 1 AND (org_type = 2 or org_type = 3)
                ORDER BY org_code ASC";

            return await _organizationRepository.ExecuteQueryAsync<OrganizationLookupDto>(sql);
        }

        public async Task<List<GoodsGroupLookupDto>> GetAllGoodsGroupsAsync()
        {
            var sql = @"
                SELECT goods_group_id AS Id, goods_group_code AS GoodsGroupCode, goods_group_name AS GoodsGroupName
                FROM rfid_owner.goods_group
                WHERE status = 1
                ORDER BY goods_group_code ASC";

            return await _goodsGroupRepository.ExecuteQueryAsync<GoodsGroupLookupDto>(sql);
        }

        public async Task<List<GoodsLookupDto>> GetAllGoodsAsync()
        {
            var sql = @"
                SELECT goods_id AS Id, goods_code AS GoodsCode, goods_name AS GoodsName, goods_group_id AS GoodsGroupId
                FROM rfid_owner.goods
                WHERE status = 1
                ORDER BY goods_code ASC";

            return await _goodsRepository.ExecuteQueryAsync<GoodsLookupDto>(sql);
        }

        public async Task<List<DomainValueLookupDto>> GetDomainValuesByTypeAsync(string domainType)
        {
            var sql = @"
                SELECT domain_id AS Id, domain_type AS DomainType, code AS Code, name AS Name, value AS Value
                FROM rfid_owner.domain_value
                WHERE domain_type = @domainType AND status = 1
                ORDER BY sort_order ASC";

            return await _domainValueRepository.ExecuteQueryAsync<DomainValueLookupDto>(sql, new { domainType });
        }
    }
}
