using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace MEFOBASE.Configuration
{
    [Table("ConfigFields")]
    public class ConfigField : FullAuditedEntity
    {

        [Required]
        [StringLength(ConfigFieldConsts.MaxEntityNameLength, MinimumLength = ConfigFieldConsts.MinEntityNameLength)]
        public virtual string EntityName { get; set; }

        [Required]
        [StringLength(ConfigFieldConsts.MaxFieldNameLength, MinimumLength = ConfigFieldConsts.MinFieldNameLength)]
        public virtual string FieldName { get; set; }

        [Required]
        [StringLength(ConfigFieldConsts.MaxTitleLength, MinimumLength = ConfigFieldConsts.MinTitleLength)]
        public virtual string Title { get; set; }

        public virtual int DisplayOrder { get; set; }

    }
}