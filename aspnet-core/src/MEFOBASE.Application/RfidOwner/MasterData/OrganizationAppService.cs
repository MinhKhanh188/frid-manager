using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Linq.Extensions;
using Abp.UI;
using MEFOBASE.Infrastructure.Repositories;
using MEFOBASE.RfidOwner.MasterData.Dto;

namespace MEFOBASE.RfidOwner.MasterData
{
    [AbpAuthorize]
    public class OrganizationAppService : MEFOBASEAppServiceBase, IOrganizationAppService
    {
        private readonly IRfidRepositoryBase<Organization> _orgRepository;

        public OrganizationAppService(IRfidRepositoryBase<Organization> orgRepository)
        {
            _orgRepository = orgRepository;
        }

        public async Task<PagedResultDto<OrganizationListDto>> GetPagedOrganizations(GetOrganizationsInput input)
        {
            var query = _orgRepository.GetAll();

            var joined = from o in query
                         join p in query on o.ParentOrgId equals p.Id into parentJoined
                         from parent in parentJoined.DefaultIfEmpty()
                         select new OrganizationListDto
                         {
                             Id = o.Id,
                             OrgCode = o.OrgCode,
                             OrgName = o.OrgName,
                             OrgType = o.OrgType,
                             ParentOrgId = o.ParentOrgId,
                             ParentOrgName = parent != null ? parent.OrgName : null,
                             CodePath = o.CodePath,
                             ContractNo = o.ContractNo,
                             ContactName = o.ContactName,
                             ContactPhone = o.ContactPhone,
                             Province = o.Province,
                             Status = o.Status,
                             CreatedAt = o.CreatedAt
                         };

            joined = joined
                .WhereIf(!string.IsNullOrWhiteSpace(input.OrgCode), x => x.OrgCode.Contains(input.OrgCode))
                .WhereIf(!string.IsNullOrWhiteSpace(input.OrgName), x => x.OrgName.Contains(input.OrgName))
                .WhereIf(input.OrgType.HasValue, x => x.OrgType == input.OrgType.Value)
                .WhereIf(input.Status.HasValue, x => x.Status == input.Status.Value);

            var totalCount = await joined.CountAsync();

            string sorting = string.IsNullOrWhiteSpace(input.Sorting) ? "CreatedAt desc" : input.Sorting;
            var items = await joined
                .OrderBy(sorting)
                .PageBy(input)
                .ToListAsync();

            return new PagedResultDto<OrganizationListDto>(totalCount, items);
        }

        public async Task<OrganizationDetailDto> GetOrganizationDetail(long id)
        {
            var query = _orgRepository.GetAll();

            var result = await (from o in query
                                join p in query on o.ParentOrgId equals p.Id into parentJoined
                                from parent in parentJoined.DefaultIfEmpty()
                                where o.Id == id
                                select new OrganizationDetailDto
                                {
                                    Id = o.Id,
                                    OrgCode = o.OrgCode,
                                    OrgName = o.OrgName,
                                    OrgType = o.OrgType,
                                    ParentOrgId = o.ParentOrgId,
                                    ParentOrgName = parent != null ? parent.OrgName : null,
                                    CodePath = o.CodePath,
                                    ContractNo = o.ContractNo,
                                    ContractDate = o.ContractDate,
                                    ContactName = o.ContactName,
                                    ContactPhone = o.ContactPhone,
                                    ContactEmail = o.ContactEmail,
                                    Province = o.Province,
                                    District = o.District,
                                    AddressLine = o.AddressLine,
                                    Status = o.Status,
                                    CreatedAt = o.CreatedAt,
                                    UpdatedAt = o.UpdatedAt
                                }).FirstOrDefaultAsync();

            if (result == null)
                throw new UserFriendlyException("Không tìm thấy tổ chức.");

            return result;
        }

        public async Task<long> CreateOrganization(CreateOrUpdateOrganizationInput input)
        {
            var exists = await _orgRepository.GetAll()
                .AnyAsync(x => x.OrgCode == input.OrgCode);
            if (exists)
                throw new UserFriendlyException($"Mã tổ chức '{input.OrgCode}' đã tồn tại.");

            string parentCodePath = null;
            if (input.ParentOrgId.HasValue)
            {
                var parent = await _orgRepository.GetAll()
                    .Where(x => x.Id == input.ParentOrgId.Value && x.Status == 1)
                    .FirstOrDefaultAsync();
                if (parent == null)
                    throw new UserFriendlyException("Tổ chức cha không tồn tại hoặc đã ngừng hoạt động.");
                parentCodePath = parent.CodePath;
            }

            var newIdResult = await _orgRepository.ExecuteQueryAsync<long>(
                "SELECT nextval('rfid_owner.org_id_seq')");
            var newId = newIdResult[0];

            var codePath = input.ParentOrgId.HasValue
                ? $"{parentCodePath}/{newId}"
                : newId.ToString();

            var now = DateTime.UtcNow;
            await _orgRepository.InsertAsync(new Organization
            {
                Id = newId,
                OrgCode = input.OrgCode,
                OrgName = input.OrgName,
                OrgType = input.OrgType,
                ParentOrgId = input.ParentOrgId,
                CodePath = codePath,
                ContractNo = input.ContractNo,
                ContractDate = input.ContractDate,
                ContactName = input.ContactName,
                ContactPhone = input.ContactPhone,
                ContactEmail = input.ContactEmail,
                Province = input.Province,
                District = input.District,
                AddressLine = input.AddressLine,
                Status = 1,
                CreatedAt = now,
                UpdatedAt = now
            });

            return newId;
        }

        public async Task UpdateOrganization(CreateOrUpdateOrganizationInput input)
        {
            if (!input.Id.HasValue)
                throw new UserFriendlyException("Id là bắt buộc khi cập nhật.");

            var entity = await _orgRepository.GetAll()
                .FirstOrDefaultAsync(x => x.Id == input.Id.Value);
            if (entity == null)
                throw new UserFriendlyException("Không tìm thấy tổ chức.");

            var exists = await _orgRepository.GetAll()
                .AnyAsync(x => x.OrgCode == input.OrgCode && x.Id != input.Id.Value);
            if (exists)
                throw new UserFriendlyException($"Mã tổ chức '{input.OrgCode}' đã tồn tại.");

            entity.OrgCode = input.OrgCode;
            entity.OrgName = input.OrgName;
            entity.OrgType = input.OrgType;
            entity.ParentOrgId = input.ParentOrgId;
            entity.ContractNo = input.ContractNo;
            entity.ContractDate = input.ContractDate;
            entity.ContactName = input.ContactName;
            entity.ContactPhone = input.ContactPhone;
            entity.ContactEmail = input.ContactEmail;
            entity.Province = input.Province;
            entity.District = input.District;
            entity.AddressLine = input.AddressLine;
            entity.UpdatedAt = DateTime.UtcNow;

            await _orgRepository.UpdateAsync(entity);
        }

        public async Task DeactivateOrganization(long id)
        {
            var entity = await _orgRepository.GetAll()
                .FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null)
                throw new UserFriendlyException("Không tìm thấy tổ chức.");

            var hasChildren = await _orgRepository.GetAll()
                .AnyAsync(x => x.ParentOrgId == id && x.Status == 1);
            if (hasChildren)
                throw new UserFriendlyException("Không thể ngừng hoạt động tổ chức đang có tổ chức con.");

            entity.Status = 0;
            entity.UpdatedAt = DateTime.UtcNow;

            await _orgRepository.UpdateAsync(entity);
        }
    }
}
