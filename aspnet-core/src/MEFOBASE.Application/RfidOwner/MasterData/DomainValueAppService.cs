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
    public class DomainValueAppService : MEFOBASEAppServiceBase, IDomainValueAppService
    {
        private readonly IRfidRepositoryBase<DomainValue> _domainValueRepository;

        public DomainValueAppService(IRfidRepositoryBase<DomainValue> domainValueRepository)
        {
            _domainValueRepository = domainValueRepository;
        }

        public async Task<PagedResultDto<DomainValueListDto>> GetPagedDomainValues(GetDomainValuesInput input)
        {
            var query = _domainValueRepository.GetAll()
                .WhereIf(!string.IsNullOrWhiteSpace(input.DomainType), x => x.DomainType == input.DomainType)
                .WhereIf(!string.IsNullOrWhiteSpace(input.Code), x => x.Code.Contains(input.Code))
                .WhereIf(input.Status.HasValue, x => x.Status == input.Status.Value)
                .Select(x => new DomainValueListDto
                {
                    Id = x.Id,
                    DomainType = x.DomainType,
                    Code = x.Code,
                    Name = x.Name,
                    Value = x.Value,
                    SortOrder = x.SortOrder,
                    Status = x.Status,
                    Description = x.Description,
                    CreatedAt = x.CreatedAt
                });

            var totalCount = await query.CountAsync();

            string sorting = string.IsNullOrWhiteSpace(input.Sorting) ? "DomainType asc, SortOrder asc" : input.Sorting;
            var items = await query
                .OrderBy(sorting)
                .PageBy(input)
                .ToListAsync();

            return new PagedResultDto<DomainValueListDto>(totalCount, items);
        }

        public async Task<long> CreateDomainValue(CreateOrUpdateDomainValueInput input)
        {
            var exists = await _domainValueRepository.GetAll()
                .AnyAsync(x => x.DomainType == input.DomainType && x.Code == input.Code);
            if (exists)
                throw new UserFriendlyException($"Mã '{input.Code}' đã tồn tại trong nhóm '{input.DomainType}'.");

            var newIdResult = await _domainValueRepository.ExecuteQueryAsync<long>(
                "SELECT nextval('rfid_owner.domain_id_seq')");
            var newId = newIdResult[0];

            var now = DateTime.UtcNow;
            await _domainValueRepository.InsertAsync(new DomainValue
            {
                Id = newId,
                DomainType = input.DomainType,
                Code = input.Code,
                Name = input.Name,
                Value = input.Value,
                SortOrder = input.SortOrder,
                Status = 1,
                Description = input.Description,
                CreatedAt = now,
                UpdatedAt = now
            });

            return newId;
        }

        public async Task UpdateDomainValue(CreateOrUpdateDomainValueInput input)
        {
            if (!input.Id.HasValue)
                throw new UserFriendlyException("Id là bắt buộc khi cập nhật.");

            var entity = await _domainValueRepository.GetAll()
                .FirstOrDefaultAsync(x => x.Id == input.Id.Value);
            if (entity == null)
                throw new UserFriendlyException("Không tìm thấy domain value.");

            var exists = await _domainValueRepository.GetAll()
                .AnyAsync(x => x.DomainType == input.DomainType && x.Code == input.Code && x.Id != input.Id.Value);
            if (exists)
                throw new UserFriendlyException($"Mã '{input.Code}' đã tồn tại trong nhóm '{input.DomainType}'.");

            entity.DomainType = input.DomainType;
            entity.Code = input.Code;
            entity.Name = input.Name;
            entity.Value = input.Value;
            entity.SortOrder = input.SortOrder;
            entity.Description = input.Description;
            entity.UpdatedAt = DateTime.UtcNow;

            await _domainValueRepository.UpdateAsync(entity);
        }

        public async Task DeactivateDomainValue(long id)
        {
            var entity = await _domainValueRepository.GetAll()
                .FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null)
                throw new UserFriendlyException("Không tìm thấy domain value.");

            entity.Status = 0;
            entity.UpdatedAt = DateTime.UtcNow;

            await _domainValueRepository.UpdateAsync(entity);
        }
    }
}
