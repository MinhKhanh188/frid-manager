using Abp.Application.Services.Dto;
using System;

namespace MEFOBASE.Configuration.Dtos
{
    public class GetAllConfigFieldsForExcelInput
    {
        public string Filter { get; set; }

        public string EntityNameFilter { get; set; }

        public string FieldNameFilter { get; set; }

        public string TitleFilter { get; set; }

        public int? MaxDisplayOrderFilter { get; set; }
        public int? MinDisplayOrderFilter { get; set; }

    }
}