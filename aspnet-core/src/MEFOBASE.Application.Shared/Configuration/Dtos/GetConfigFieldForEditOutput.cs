using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.Configuration.Dtos
{
    public class GetConfigFieldForEditOutput
    {
        public CreateOrEditConfigFieldDto ConfigField { get; set; }

    }
}