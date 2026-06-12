using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace MEFOBASE.Common
{
    [Table("FileAttachments")]
    public class FileAttachment : FullAuditedEntity
    {

        [Required]
        [StringLength(FileAttachmentConsts.MaxFileNameLength, MinimumLength = FileAttachmentConsts.MinFileNameLength)]
        public virtual string FileName { get; set; }

        [Required]
        [StringLength(FileAttachmentConsts.MaxExtensionLength, MinimumLength = FileAttachmentConsts.MinExtensionLength)]
        public virtual string Extension { get; set; }

        [Required]
        public virtual string FilePath { get; set; }

        public virtual long Size { get; set; }

        [Required]
        [StringLength(FileAttachmentConsts.MaxReferenceTypeLength, MinimumLength = FileAttachmentConsts.MinReferenceTypeLength)]
        public virtual string ReferenceType { get; set; }

        public virtual long ReferenceId { get; set; }

    }
}