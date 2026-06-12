using Abp.Application.Services.Dto;
using System;

namespace MEFOBASE.TransportManagement.Aircrafts.Dtos
{
    public class GetAllAircraftApprovalsForExcelInput
    {
        public string Filter { get; set; }

        public string CodeFilter { get; set; }

        public string NameFilter { get; set; }

        public string ContentFilter { get; set; }

        public string StatusFilter { get; set; }

        public string AircraftRegNoFilter { get; set; }

        public string UserNameFilter { get; set; }

        public string UserName2Filter { get; set; }

    }
}