using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.MasterData.Dtos
{
    public class AdministrativeCategoryDto : EntityDto
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public string FullName { get; set; }

        public string UnitType { get; set; }

        public string ManagerUnitCode { get; set; }

        public bool Status { get; set; }

        public string CodeName { get; set; }


    }
}