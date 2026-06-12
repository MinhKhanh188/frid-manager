using Abp.Application.Services.Dto;
using System;

namespace MEFOBASE.VehicleControlManager.CommercialPilots.Dtos
{
    public class GetAllCommercialPilotsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string NumberIDFilter { get; set; }

        public string NameFilter { get; set; }

        public string IdentityNumberFilter { get; set; }

        public string PlaceOfBirthFilter { get; set; }

        public string SexFilter { get; set; }

        public string HeightFilter { get; set; }

        public string WeightFilter { get; set; }

        public string HairColorFilter { get; set; }

        public string EyeColorFilter { get; set; }

        public string StatusFilter { get; set; }
        public string ActiveFilter { get; set; }

        public string RejectionReasonFilter { get; set; }

        public int? CountryIdFilter { get; set; }

    }
}