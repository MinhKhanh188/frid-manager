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
    public class StaffAppService : MEFOBASEAppServiceBase, IStaffAppService
    {
        private readonly IRfidRepositoryBase<Staff> _staffRepository;
        private readonly IRfidRepositoryBase<Organization> _orgRepository;

        public StaffAppService(
            IRfidRepositoryBase<Staff> staffRepository,
            IRfidRepositoryBase<Organization> orgRepository)
        {
            _staffRepository = staffRepository;
            _orgRepository = orgRepository;
        }

        public async Task<PagedResultDto<StaffListDto>> GetPagedStaffs(GetStaffsInput input)
        {
            var query = from s in _staffRepository.GetAll()
                        join o in _orgRepository.GetAll() on s.OrgId equals o.Id into orgJoined
                        from org in orgJoined.DefaultIfEmpty()
                        select new StaffListDto
                        {
                            Id = s.Id,
                            StaffCode = s.StaffCode,
                            StaffName = s.StaffName,
                            Username = s.Username,
                            OrgId = s.OrgId,
                            OrgName = org != null ? org.OrgName : null,
                            StaffType = s.StaffType,
                            Phone = s.Phone,
                            Email = s.Email,
                            Status = s.Status,
                            CreatedAt = s.CreatedAt
                        };

            query = query
                .WhereIf(!string.IsNullOrWhiteSpace(input.StaffCode), x => x.StaffCode.Contains(input.StaffCode))
                .WhereIf(!string.IsNullOrWhiteSpace(input.StaffName), x => x.StaffName.Contains(input.StaffName))
                .WhereIf(input.StaffType.HasValue, x => x.StaffType == input.StaffType.Value)
                .WhereIf(input.OrgId.HasValue, x => x.OrgId == input.OrgId.Value)
                .WhereIf(input.Status.HasValue, x => x.Status == input.Status.Value);

            var totalCount = await query.CountAsync();

            string sorting = string.IsNullOrWhiteSpace(input.Sorting) ? "CreatedAt desc" : input.Sorting;
            var items = await query
                .OrderBy(sorting)
                .PageBy(input)
                .ToListAsync();

            return new PagedResultDto<StaffListDto>(totalCount, items);
        }

        public async Task<StaffDetailDto> GetStaffDetail(long id)
        {
            var result = await (from s in _staffRepository.GetAll()
                                join o in _orgRepository.GetAll() on s.OrgId equals o.Id into orgJoined
                                from org in orgJoined.DefaultIfEmpty()
                                where s.Id == id
                                select new StaffDetailDto
                                {
                                    Id = s.Id,
                                    StaffCode = s.StaffCode,
                                    StaffName = s.StaffName,
                                    Username = s.Username,
                                    OrgId = s.OrgId,
                                    OrgName = org != null ? org.OrgName : null,
                                    StaffType = s.StaffType,
                                    Phone = s.Phone,
                                    Email = s.Email,
                                    Status = s.Status,
                                    CreatedAt = s.CreatedAt,
                                    UpdatedAt = s.UpdatedAt
                                }).FirstOrDefaultAsync();

            if (result == null)
                throw new UserFriendlyException("Không tìm thấy nhân viên.");

            return result;
        }

        public async Task<long> CreateStaff(CreateOrUpdateStaffInput input)
        {
            var codeExists = await _staffRepository.GetAll()
                .AnyAsync(x => x.StaffCode == input.StaffCode);
            if (codeExists)
                throw new UserFriendlyException($"Mã nhân viên '{input.StaffCode}' đã tồn tại.");

            if (!string.IsNullOrWhiteSpace(input.Username))
            {
                var usernameTaken = await _staffRepository.GetAll()
                    .AnyAsync(x => x.Username == input.Username);
                if (usernameTaken)
                    throw new UserFriendlyException($"Username '{input.Username}' đã được sử dụng.");
            }

            if (input.OrgId.HasValue)
            {
                var orgExists = await _orgRepository.GetAll()
                    .AnyAsync(x => x.Id == input.OrgId.Value && x.Status == 1);
                if (!orgExists)
                    throw new UserFriendlyException("Tổ chức không tồn tại hoặc đã ngừng hoạt động.");
            }

            var newIdResult = await _staffRepository.ExecuteQueryAsync<long>(
                "SELECT nextval('rfid_owner.staff_id_seq')");
            var newId = newIdResult[0];

            var now = DateTime.UtcNow;
            await _staffRepository.InsertAsync(new Staff
            {
                Id = newId,
                StaffCode = input.StaffCode,
                StaffName = input.StaffName,
                Username = input.Username,
                OrgId = input.OrgId,
                StaffType = input.StaffType,
                Phone = input.Phone,
                Email = input.Email,
                Status = 1,
                CreatedAt = now,
                UpdatedAt = now
            });

            return newId;
        }

        public async Task UpdateStaff(CreateOrUpdateStaffInput input)
        {
            if (!input.Id.HasValue)
                throw new UserFriendlyException("Id là bắt buộc khi cập nhật.");

            var entity = await _staffRepository.GetAll()
                .FirstOrDefaultAsync(x => x.Id == input.Id.Value);
            if (entity == null)
                throw new UserFriendlyException("Không tìm thấy nhân viên.");

            var codeExists = await _staffRepository.GetAll()
                .AnyAsync(x => x.StaffCode == input.StaffCode && x.Id != input.Id.Value);
            if (codeExists)
                throw new UserFriendlyException($"Mã nhân viên '{input.StaffCode}' đã tồn tại.");

            if (!string.IsNullOrWhiteSpace(input.Username))
            {
                var usernameTaken = await _staffRepository.GetAll()
                    .AnyAsync(x => x.Username == input.Username && x.Id != input.Id.Value);
                if (usernameTaken)
                    throw new UserFriendlyException($"Username '{input.Username}' đã được sử dụng.");
            }

            if (input.OrgId.HasValue)
            {
                var orgExists = await _orgRepository.GetAll()
                    .AnyAsync(x => x.Id == input.OrgId.Value && x.Status == 1);
                if (!orgExists)
                    throw new UserFriendlyException("Tổ chức không tồn tại hoặc đã ngừng hoạt động.");
            }

            entity.StaffCode = input.StaffCode;
            entity.StaffName = input.StaffName;
            entity.Username = input.Username;
            entity.OrgId = input.OrgId;
            entity.StaffType = input.StaffType;
            entity.Phone = input.Phone;
            entity.Email = input.Email;
            entity.UpdatedAt = DateTime.UtcNow;

            await _staffRepository.UpdateAsync(entity);
        }

        public async Task DeactivateStaff(long id)
        {
            var entity = await _staffRepository.GetAll()
                .FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null)
                throw new UserFriendlyException("Không tìm thấy nhân viên.");

            entity.Status = 0;
            entity.UpdatedAt = DateTime.UtcNow;

            await _staffRepository.UpdateAsync(entity);
        }
    }
}
