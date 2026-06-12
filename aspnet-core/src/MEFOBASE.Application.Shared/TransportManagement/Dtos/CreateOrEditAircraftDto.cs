using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.TransportManagement.Dtos
{
    public class CreateOrEditAircraftDto : EntityDto<int?>
    {

        [Required]
        [StringLength(AircraftConsts.MaxRegNoLength, MinimumLength = AircraftConsts.MinRegNoLength)]
        public string RegNo { get; set; }

        [Required]
        [StringLength(AircraftConsts.MaxSerialNoLength, MinimumLength = AircraftConsts.MinSerialNoLength)]
        public string SerialNo { get; set; }

        public bool AirworthyCertNo { get; set; }

        [Required]
        [StringLength(AircraftConsts.MaxStatusLength, MinimumLength = AircraftConsts.MinStatusLength)]
        public string Status { get; set; }

        public string MetaData { get; set; }

        public int AircraftTypeId { get; set; }

        public int ExploitationTypeId { get; set; }

        public int AirlineId { get; set; }
        public string Note { get; set; }
        public string ActiveStatus { get; set; }


    }
}