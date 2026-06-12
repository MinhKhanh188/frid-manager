using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.Configuration.Dtos
{
    public class ConfigFieldDto : EntityDto
    {
        public string EntityName { get; set; }

        public string FieldName { get; set; }

        public string Title { get; set; }

        public int DisplayOrder { get; set; }
        public bool IsCreated { get; set; }

    }
}