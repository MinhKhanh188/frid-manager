using Abp.Application.Services.Dto;
using System;

namespace MEFOBASE.Common.Dtos
{
    public class GetAllFileAttachmentsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string FileNameFilter { get; set; }

        public string ExtensionFilter { get; set; }

        public string FilePathFilter { get; set; }

        public long? MaxSizeFilter { get; set; }
        public long? MinSizeFilter { get; set; }

        public string ReferenceTypeFilter { get; set; }

        public long? MaxReferenceIdFilter { get; set; }
        public long? MinReferenceIdFilter { get; set; }

    }
}