using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using MEFOBASE.Common.Dtos;
using Abp.Application.Services.Dto;
using MEFOBASE.Authorization;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace MEFOBASE.Common
{
    [AbpAuthorize]
    public class FileAttachmentsAppService : MEFOBASEAppServiceBase, IFileAttachmentsAppService
    {
        private readonly IRepository<FileAttachment> _fileAttachmentRepository;
        private readonly IFileAppService _fileAppService;

        public FileAttachmentsAppService(IRepository<FileAttachment> fileAttachmentRepository, IFileAppService fileAppService)
        {
            _fileAttachmentRepository = fileAttachmentRepository;
            _fileAppService = fileAppService;
        }

        public virtual async Task<PagedResultDto<GetFileAttachmentForViewDto>> GetAll(GetAllFileAttachmentsInput input)
        {

            var filteredFileAttachments = _fileAttachmentRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.FileName.Contains(input.Filter) || e.Extension.Contains(input.Filter) || e.FilePath.Contains(input.Filter) || e.ReferenceType.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FileNameFilter), e => e.FileName.Contains(input.FileNameFilter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ExtensionFilter), e => e.Extension.Contains(input.ExtensionFilter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter), e => e.FilePath.Contains(input.FilePathFilter))
                        .WhereIf(input.MinSizeFilter != null, e => e.Size >= input.MinSizeFilter)
                        .WhereIf(input.MaxSizeFilter != null, e => e.Size <= input.MaxSizeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ReferenceTypeFilter), e => e.ReferenceType.Contains(input.ReferenceTypeFilter))
                        .WhereIf(input.MinReferenceIdFilter != null, e => e.ReferenceId >= input.MinReferenceIdFilter)
                        .WhereIf(input.MaxReferenceIdFilter != null, e => e.ReferenceId <= input.MaxReferenceIdFilter);

            var pagedAndFilteredFileAttachments = filteredFileAttachments
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var fileAttachments = from o in pagedAndFilteredFileAttachments
                                  select new
                                  {

                                      o.FileName,
                                      o.Extension,
                                      o.FilePath,
                                      o.Size,
                                      o.ReferenceType,
                                      o.ReferenceId,
                                      Id = o.Id
                                  };

            var totalCount = await filteredFileAttachments.CountAsync();

            var dbList = await fileAttachments.ToListAsync();
            var results = new List<GetFileAttachmentForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetFileAttachmentForViewDto()
                {
                    FileAttachment = new FileAttachmentDto
                    {

                        FileName = o.FileName,
                        Extension = o.Extension,
                        FilePath = o.FilePath,
                        Size = o.Size,
                        ReferenceType = o.ReferenceType,
                        ReferenceId = o.ReferenceId,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetFileAttachmentForViewDto>(
                totalCount,
                results
            );

        }

        public virtual async Task<GetFileAttachmentForViewDto> GetFileAttachmentForView(int id)
        {
            var fileAttachment = await _fileAttachmentRepository.GetAsync(id);

            var output = new GetFileAttachmentForViewDto { FileAttachment = ObjectMapper.Map<FileAttachmentDto>(fileAttachment) };

            return output;
        }

        public virtual async Task<GetFileAttachmentForFunctionDto> GetFileAttachmentForFunction(int referenceId, string referenceType)
        {
            var fileAttachment = await _fileAttachmentRepository.GetAllListAsync(x => x.ReferenceId == referenceId && x.ReferenceType.Equals(referenceType));
            var output = new GetFileAttachmentForFunctionDto { FileAttachments = ObjectMapper.Map<List<CreateOrEditFileAttachmentDto>>(fileAttachment) };

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_FileAttachments_Edit)]
        public virtual async Task<GetFileAttachmentForEditOutput> GetFileAttachmentForEdit(EntityDto input)
        {
            var fileAttachment = await _fileAttachmentRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetFileAttachmentForEditOutput { FileAttachment = ObjectMapper.Map<CreateOrEditFileAttachmentDto>(fileAttachment) };

            return output;
        }

        public virtual async Task CreateOrEdit(CreateOrEditFileAttachmentDto input)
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

        [AbpAuthorize(AppPermissions.Pages_FileAttachments_Create)]
        protected virtual async Task Create(CreateOrEditFileAttachmentDto input)
        {
            var fileAttachment = ObjectMapper.Map<FileAttachment>(input);

            await _fileAttachmentRepository.InsertAsync(fileAttachment);

        }

        [AbpAuthorize(AppPermissions.Pages_FileAttachments_Edit)]
        protected virtual async Task Update(CreateOrEditFileAttachmentDto input)
        {
            var fileAttachment = await _fileAttachmentRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, fileAttachment);

        }

        public virtual async Task Delete(CreateOrEditFileAttachmentDto input)
        {
            await _fileAttachmentRepository.DeleteAsync(input.Id.Value);
            await _fileAppService.DeleteFiles(new List<string> { input.FilePath });
        }
    }
}