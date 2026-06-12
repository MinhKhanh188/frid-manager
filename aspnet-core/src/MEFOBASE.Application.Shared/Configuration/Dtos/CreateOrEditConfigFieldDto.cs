using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.Configuration.Dtos
{
    public class CreateOrEditConfigFieldDto : EntityDto<int?>
    {

        [Required]
        [StringLength(ConfigFieldConsts.MaxEntityNameLength, MinimumLength = ConfigFieldConsts.MinEntityNameLength)]
        public string EntityName { get; set; }

        [Required]
        [StringLength(ConfigFieldConsts.MaxFieldNameLength, MinimumLength = ConfigFieldConsts.MinFieldNameLength)]
        public string FieldName { get; set; }

        [Required]
        [StringLength(ConfigFieldConsts.MaxTitleLength, MinimumLength = ConfigFieldConsts.MinTitleLength)]
        public string Title { get; set; }

        public int DisplayOrder { get; set; }

    }
}