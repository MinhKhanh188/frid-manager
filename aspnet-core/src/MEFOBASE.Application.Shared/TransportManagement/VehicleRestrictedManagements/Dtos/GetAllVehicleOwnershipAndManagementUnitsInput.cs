using Abp.Application.Services.Dto;
using System;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class GetAllVehicleOwnershipAndManagementUnitsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string CategoryFilter { get; set; }

        public string NameFilter { get; set; }

        public string CityFilter { get; set; }

        public string PostalCodeFilter { get; set; }

        public string StateOrProvinceFilter { get; set; }

        public string Address1Filter { get; set; }

        public string Address2Filter { get; set; }

        public string PhoneNumberFilter { get; set; }

        public string FaxNumberFilter { get; set; }

        public string EmailFilter { get; set; }

        public DateTime? MaxEffectiveDateFilter { get; set; }
        public DateTime? MinEffectiveDateFilter { get; set; }

        public string StatusFilter { get; set; }

        public string CountryNameViFilter { get; set; }

    }
}