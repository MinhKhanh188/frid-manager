using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.MasterData.Dtos
{
    public class GetAdministrativeCategoryForEditOutput
    {
        public CreateOrEditAdministrativeCategoryDto AdministrativeCategory { get; set; }

    }
}