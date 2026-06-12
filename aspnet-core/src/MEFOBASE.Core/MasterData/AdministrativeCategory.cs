using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace MEFOBASE.MasterData
{
    [Table("AdministrativeCategories")]
    public class AdministrativeCategory : Entity
    {

        [Required]
        [StringLength(AdministrativeCategoryConsts.MaxCodeLength, MinimumLength = AdministrativeCategoryConsts.MinCodeLength)]
        public virtual string Code { get; set; }

        [Required]
        [StringLength(AdministrativeCategoryConsts.MaxNameLength, MinimumLength = AdministrativeCategoryConsts.MinNameLength)]
        public virtual string Name { get; set; }

        [StringLength(AdministrativeCategoryConsts.MaxFullNameLength, MinimumLength = AdministrativeCategoryConsts.MinFullNameLength)]
        public virtual string FullName { get; set; }

        [Required]
        [StringLength(AdministrativeCategoryConsts.MaxUnitTypeLength, MinimumLength = AdministrativeCategoryConsts.MinUnitTypeLength)]
        public virtual string UnitType { get; set; }

        [StringLength(AdministrativeCategoryConsts.MaxManagerUnitCodeLength, MinimumLength = AdministrativeCategoryConsts.MinManagerUnitCodeLength)]
        public virtual string ManagerUnitCode { get; set; }

        public virtual bool Status { get; set; }



    }
}