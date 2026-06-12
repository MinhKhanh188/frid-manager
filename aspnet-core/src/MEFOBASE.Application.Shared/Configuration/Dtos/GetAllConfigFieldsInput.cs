using Abp.Application.Services.Dto;
using System;

namespace MEFOBASE.Configuration.Dtos
{
    public class GetAllConfigFieldsInput
    {
        public string Filter { get; set; }

        public string EntityNameFilter { get; set; }

        public string FieldNameFilter { get; set; }

        public string TitleFilter { get; set; }


    }
}