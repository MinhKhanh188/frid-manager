using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.Common.Dtos
{
    public class CreateOrEditFileAttachmentDto : FullAuditedEntityDto<int?>
    {

        [Required]
        [StringLength(FileAttachmentConsts.MaxFileNameLength, MinimumLength = FileAttachmentConsts.MinFileNameLength)]
        public string FileName { get; set; }

        [Required]
        [StringLength(FileAttachmentConsts.MaxExtensionLength, MinimumLength = FileAttachmentConsts.MinExtensionLength)]
        public string Extension { get; set; }

        [Required]
        public string FilePath { get; set; }

        public long Size { get; set; }

        [StringLength(FileAttachmentConsts.MaxReferenceTypeLength, MinimumLength = FileAttachmentConsts.MinReferenceTypeLength)]
        public string ReferenceType { get; set; }

        public long ReferenceId { get; set; }

    }
}