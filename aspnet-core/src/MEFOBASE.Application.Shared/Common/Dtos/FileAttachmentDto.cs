using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.Common.Dtos
{
    public class FileAttachmentDto : EntityDto
    {
        public string FileName { get; set; }

        public string Extension { get; set; }

        public string FilePath { get; set; }

        public long Size { get; set; }

        public string ReferenceType { get; set; }

        public long ReferenceId { get; set; }

    }
}