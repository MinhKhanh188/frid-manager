using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.VehicleControlManager.AirTransportPilots.Dtos
{
    public class AirTransportPilotDto : EntityDto<long>
    {
        public string NumberID { get; set; }

        public string Name { get; set; }

        public string IdentityNumber { get; set; }

        public string PlaceOfBirth { get; set; }

        public string Sex { get; set; }

        public string Height { get; set; }

        public string Weight { get; set; }

        public string HairColor { get; set; }

        public string EyeColor { get; set; }

        public string Status { get; set; }

        public string RejectionReason { get; set; }

        public int CountryId { get; set; }

        public DateTime DateOfBirth { get; set; }
        public DateTime CreationTime { get; set; }

        public string Active { get; set; }


    }
}