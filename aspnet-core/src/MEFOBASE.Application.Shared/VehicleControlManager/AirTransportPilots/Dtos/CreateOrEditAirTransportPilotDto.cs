using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using MEFOBASE.Common.Dtos;

namespace MEFOBASE.VehicleControlManager.Dtos
{
    public class CreateOrEditAirTransportPilotDto : EntityDto<long?>
    {

        [Required]
        [StringLength(AirTransportPilotConsts.MaxNumberIDLength, MinimumLength = AirTransportPilotConsts.MinNumberIDLength)]
        public string NumberID { get; set; }

        [Required]
        [StringLength(AirTransportPilotConsts.MaxNameLength, MinimumLength = AirTransportPilotConsts.MinNameLength)]
        public string Name { get; set; }

        [Required]
        [StringLength(AirTransportPilotConsts.MaxIdentityNumberLength, MinimumLength = AirTransportPilotConsts.MinIdentityNumberLength)]
        public string IdentityNumber { get; set; }

        public DateTime DateOfBirth { get; set; }

        [Required]
        [StringLength(AirTransportPilotConsts.MaxPlaceOfBirthLength, MinimumLength = AirTransportPilotConsts.MinPlaceOfBirthLength)]
        public string PlaceOfBirth { get; set; }

        [Required]
        [StringLength(AirTransportPilotConsts.MaxSexLength, MinimumLength = AirTransportPilotConsts.MinSexLength)]
        public string Sex { get; set; }

        [StringLength(AirTransportPilotConsts.MaxHeightLength, MinimumLength = AirTransportPilotConsts.MinHeightLength)]
        public string Height { get; set; }

        [StringLength(AirTransportPilotConsts.MaxWeightLength, MinimumLength = AirTransportPilotConsts.MinWeightLength)]
        public string Weight { get; set; }

        [StringLength(AirTransportPilotConsts.MaxHairColorLength, MinimumLength = AirTransportPilotConsts.MinHairColorLength)]
        public string HairColor { get; set; }

        [StringLength(AirTransportPilotConsts.MaxEyeColorLength, MinimumLength = AirTransportPilotConsts.MinEyeColorLength)]
        public string EyeColor { get; set; }

        [StringLength(AirTransportPilotConsts.MaxStatusLength, MinimumLength = AirTransportPilotConsts.MinStatusLength)]
        public string Status { get; set; }

        [StringLength(AirTransportPilotConsts.MaxActiveLength, MinimumLength = AirTransportPilotConsts.MinActiveLength)]
        public string Active { get; set; }

        public string RejectionReason { get; set; }

        public int CountryId { get; set; }

        public CreateOrEditFileAttachmentDto FileImageAttachmentAdd { get; set; }
        public CreateOrEditFileAttachmentDto FileImageAttachmentDelete { get; set; }

        public CreateOrEditFileAttachmentDto FileSignAttachmentAdd { get; set; }
        public CreateOrEditFileAttachmentDto FileSignAttachmentDelete { get; set; }

    }
}