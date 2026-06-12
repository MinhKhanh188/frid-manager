using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.TransportManagement.Dtos
{
    public class AircraftDto : EntityDto
    {
        public string RegNo { get; set; }

        public string SerialNo { get; set; }

        public bool AirworthyCertNo { get; set; }

        public string Status { get; set; }

        public string MetaData { get; set; }

        public int AircraftTypeId { get; set; }

        public int ExploitationTypeId { get; set; }

        public int AirlineId { get; set; }
        public string Note { get; set; }

        public string ActiveStatus { get; set; }
        public DateTime CreationTime { get; set; }
    }
}