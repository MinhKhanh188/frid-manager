using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.Common.Dtos
{
    public class GetFileAttachmentForEditOutput
    {
        public CreateOrEditFileAttachmentDto FileAttachment { get; set; }

    }
}