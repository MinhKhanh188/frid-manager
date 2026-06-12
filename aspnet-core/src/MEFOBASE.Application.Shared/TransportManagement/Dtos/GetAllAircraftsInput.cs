using Abp.Application.Services.Dto;
using System;

namespace MEFOBASE.TransportManagement.Dtos
{
    public class GetAllAircraftsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string RegNoFilter { get; set; }

        public string SerialNoFilter { get; set; }

        public int? AirworthyCertNoFilter { get; set; }

        public string StatusFilter { get; set; }

        public string MetaDataFilter { get; set; }

        public int? AircraftTypeAircraftTypeIdFilter { get; set; }

        public int? ExploitationTypeIdFilter { get; set; }

        public int? AirlineIdFilter { get; set; }

    }
}