using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using MEFOBASE.Configuration.Dtos;
using MEFOBASE.Dto;
using Abp.Application.Services.Dto;
using MEFOBASE.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using MEFOBASE.Storage;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MEFOBASE.Constant;
using Abp.EntityFrameworkCore.Repositories;
using Abp.Domain.Uow;
using Abp.Localization.Sources;

namespace MEFOBASE.Configuration
{
    [AbpAuthorize(AppPermissions.Pages_ConfigFields)]
    public class ConfigFieldsAppService : MEFOBASEAppServiceBase, IConfigFieldsAppService
    {
        private readonly IRepository<ConfigField> _configFieldRepository;
        private readonly IUnitOfWorkManager _unitOfWorkManager;

        public ConfigFieldsAppService(IRepository<ConfigField> configFieldRepository,
            IUnitOfWorkManager unitOfWorkManager)
        {
            _configFieldRepository = configFieldRepository;
            _unitOfWorkManager = unitOfWorkManager;
        }

        public virtual async Task<PagedResultDto<GetConfigFieldForViewDto>> GetAll(GetAllConfigFieldsInput input)
        {

            var filteredConfigFields = _configFieldRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.EntityName.Contains(input.Filter) || e.FieldName.Contains(input.Filter) || e.Title.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.EntityNameFilter), e => e.EntityName.Contains(input.EntityNameFilter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FieldNameFilter), e => e.FieldName.Contains(input.FieldNameFilter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title.Contains(input.TitleFilter));


            var pagedAndFilteredConfigFields = filteredConfigFields
                .OrderBy("displayOrder asc");

            var configFields = from o in pagedAndFilteredConfigFields
                               select new
                               {

                                   o.EntityName,
                                   o.FieldName,
                                   o.Title,
                                   o.DisplayOrder,
                                   Id = o.Id
                               };

            var totalCount = await filteredConfigFields.CountAsync();

            var dbList = await configFields.ToListAsync();
            var results = new List<GetConfigFieldForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetConfigFieldForViewDto()
                {
                    ConfigField = new ConfigFieldDto
                    {

                        EntityName = o.EntityName,
                        FieldName = o.FieldName,
                        Title = o.Title,
                        DisplayOrder = o.DisplayOrder,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetConfigFieldForViewDto>(
                totalCount,
                results
            );

        }

        public virtual async Task<GetConfigFieldForViewDto> GetConfigFieldForView(int id)
        {
            var configField = await _configFieldRepository.GetAsync(id);

            var output = new GetConfigFieldForViewDto { ConfigField = ObjectMapper.Map<ConfigFieldDto>(configField) };

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_ConfigFields_Edit)]
        public virtual async Task<GetConfigFieldForEditOutput> GetConfigFieldForEdit(EntityDto input)
        {
            var configField = await _configFieldRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetConfigFieldForEditOutput { ConfigField = ObjectMapper.Map<CreateOrEditConfigFieldDto>(configField) };

            return output;
        }

        public virtual async Task CreateOrEdit(CreateOrEditConfigFieldDto input)
        {
            if (input.Id == null)
            {
                await Create(input);
            }
            else
            {
                await Update(input);
            }
        }
        /// <summary>
        /// Cấu hình hiển thị thêm, sửa , xóa cấu hình
        /// </summary>
        /// <param name="lstInput"></param>
        /// <returns></returns>
        public virtual async Task UpdateConfigFiel(List<ConfigFieldDto> lstInput)
        {
            using var uow = _unitOfWorkManager.Begin();
            // Lấy danh sách ID cần giữ lại
            var keepIds = lstInput.Where(x => !x.IsCreated).Select(x => x.Id).ToList();

            // 1. Delete các bản ghi không có trong danh sách giữ lại
            var toDelete = await _configFieldRepository
                .GetAll()
                .Where(x => !keepIds.Contains(x.Id) && x.EntityName == TableConst.Aircraft)
                .ToListAsync();

            foreach (var item in toDelete)
            {
                await _configFieldRepository.DeleteAsync(item);
            }

            // 2. Update các bản ghi đã tồn tại
            var toUpdate = lstInput.Where(x => !x.IsCreated);
            foreach (var input in toUpdate)
            {
                var entity = await _configFieldRepository.FirstOrDefaultAsync(input.Id);
                if (entity != null)
                {
                    ObjectMapper.Map(input, entity);
                }
            }

            // 3. Insert các bản ghi mới
            var toInsert = lstInput.Where(x => x.IsCreated).Select(x =>
            {
                var entity = new ConfigField();
                ObjectMapper.Map(x, entity);
                entity.Id = 0; // Reset ID để EF tự sinh
                return entity;
            }).ToList();

            if (toInsert.Any())
            {
                await _configFieldRepository.InsertRangeAsync(toInsert);
            }

            await uow.CompleteAsync(); // Commit transaction
        }


        [AbpAuthorize(AppPermissions.Pages_ConfigFields_Create)]
        protected virtual async Task Create(CreateOrEditConfigFieldDto input)
        {
            var configField = ObjectMapper.Map<ConfigField>(input);

            await _configFieldRepository.InsertAsync(configField);

        }

        [AbpAuthorize(AppPermissions.Pages_ConfigFields_Edit)]
        protected virtual async Task Update(CreateOrEditConfigFieldDto input)
        {
            var configField = await _configFieldRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, configField);

        }

        [AbpAuthorize(AppPermissions.Pages_ConfigFields_Delete)]
        public virtual async Task Delete(EntityDto input)
        {
            await _configFieldRepository.DeleteAsync(input.Id);
        }


    }
}