using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class VehicleOwnershipAndManagementUnitDto : EntityDto<long>
    {
        public string Category { get; set; }

        public string Name { get; set; }

        public string City { get; set; }

        public string PostalCode { get; set; }

        public string StateOrProvince { get; set; }

        public string Address1 { get; set; }

        public string Address2 { get; set; }

        public string PhoneNumber { get; set; }

        public string FaxNumber { get; set; }

        public string Email { get; set; }

        public DateTime EffectiveDate { get; set; }

        public string Status { get; set; }

        public int? CountryId { get; set; }

    }
}