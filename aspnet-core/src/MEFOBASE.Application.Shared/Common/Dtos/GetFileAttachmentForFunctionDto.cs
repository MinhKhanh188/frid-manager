using System;
using System.Collections.Generic;
using System.Text;

namespace MEFOBASE.Common.Dtos
{
    public class GetFileAttachmentForFunctionDto
    {
        public List<CreateOrEditFileAttachmentDto> FileAttachments { get; set; }
    }
}
