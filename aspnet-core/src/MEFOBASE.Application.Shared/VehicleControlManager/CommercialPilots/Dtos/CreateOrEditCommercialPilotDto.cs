using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using MEFOBASE.Common.Dtos;

namespace MEFOBASE.VehicleControlManager.CommercialPilots.Dtos
{
    public class CreateOrEditCommercialPilotDto : EntityDto<long?>
    {

        [Required]
        [StringLength(CommercialPilotConsts.MaxNumberIDLength, MinimumLength = CommercialPilotConsts.MinNumberIDLength)]
        public string NumberID { get; set; }

        [Required]
        [StringLength(CommercialPilotConsts.MaxNameLength, MinimumLength = CommercialPilotConsts.MinNameLength)]
        public string Name { get; set; }

        [Required]
        [StringLength(CommercialPilotConsts.MaxIdentityNumberLength, MinimumLength = CommercialPilotConsts.MinIdentityNumberLength)]
        public string IdentityNumber { get; set; }

        public DateTime DateOfBirth { get; set; }

        [Required]
        [StringLength(CommercialPilotConsts.MaxPlaceOfBirthLength, MinimumLength = CommercialPilotConsts.MinPlaceOfBirthLength)]
        public string PlaceOfBirth { get; set; }

        [Required]
        [StringLength(CommercialPilotConsts.MaxSexLength, MinimumLength = CommercialPilotConsts.MinSexLength)]
        public string Sex { get; set; }

        [StringLength(CommercialPilotConsts.MaxHeightLength, MinimumLength = CommercialPilotConsts.MinHeightLength)]
        public string Height { get; set; }

        [StringLength(CommercialPilotConsts.MaxWeightLength, MinimumLength = CommercialPilotConsts.MinWeightLength)]
        public string Weight { get; set; }

        [StringLength(CommercialPilotConsts.MaxHairColorLength, MinimumLength = CommercialPilotConsts.MinHairColorLength)]
        public string HairColor { get; set; }

        [StringLength(CommercialPilotConsts.MaxEyeColorLength, MinimumLength = CommercialPilotConsts.MinEyeColorLength)]
        public string EyeColor { get; set; }

        [StringLength(CommercialPilotConsts.MaxStatusLength, MinimumLength = CommercialPilotConsts.MinStatusLength)]
        public string Status { get; set; }

        [StringLength(CommercialPilotConsts.MaxActiveLength, MinimumLength = CommercialPilotConsts.MinActiveLength)]
        public string Active { get; set; }

        public string RejectionReason { get; set; }

        public int CountryId { get; set; }

        public CreateOrEditFileAttachmentDto FileImageAttachmentAdd { get; set; }
        public CreateOrEditFileAttachmentDto FileImageAttachmentDelete { get; set; }

        public CreateOrEditFileAttachmentDto FileSignAttachmentAdd { get; set; }
        public CreateOrEditFileAttachmentDto FileSignAttachmentDelete { get; set; }

    }
}