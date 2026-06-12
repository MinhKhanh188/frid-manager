using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.MasterData.Dtos
{
    public class CreateOrEditAdministrativeCategoryDto : EntityDto<int?>
    {

        [Required]
        [StringLength(AdministrativeCategoryConsts.MaxCodeLength, MinimumLength = AdministrativeCategoryConsts.MinCodeLength)]
        public string Code { get; set; }

        [Required]
        [StringLength(AdministrativeCategoryConsts.MaxNameLength, MinimumLength = AdministrativeCategoryConsts.MinNameLength)]
        public string Name { get; set; }

        [StringLength(AdministrativeCategoryConsts.MaxFullNameLength, MinimumLength = AdministrativeCategoryConsts.MinFullNameLength)]
        public string FullName { get; set; }

        [Required]
        [StringLength(AdministrativeCategoryConsts.MaxUnitTypeLength, MinimumLength = AdministrativeCategoryConsts.MinUnitTypeLength)]
        public string UnitType { get; set; }

        [StringLength(AdministrativeCategoryConsts.MaxManagerUnitCodeLength, MinimumLength = AdministrativeCategoryConsts.MinManagerUnitCodeLength)]
        public string ManagerUnitCode { get; set; }

        public bool Status { get; set; }

    }
}