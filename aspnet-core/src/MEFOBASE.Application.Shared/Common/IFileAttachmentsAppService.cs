using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MEFOBASE.Common.Dtos;
using MEFOBASE.Dto;

namespace MEFOBASE.Common
{
    public interface IFileAttachmentsAppService : IApplicationService
    {
        Task<PagedResultDto<GetFileAttachmentForViewDto>> GetAll(GetAllFileAttachmentsInput input);

        Task<GetFileAttachmentForFunctionDto> GetFileAttachmentForFunction(int referenceId, string referenceType);
        Task<GetFileAttachmentForViewDto> GetFileAttachmentForView(int id);

        Task<GetFileAttachmentForEditOutput> GetFileAttachmentForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditFileAttachmentDto input);

        Task Delete(CreateOrEditFileAttachmentDto input);

    }
}