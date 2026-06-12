using Abp.Application.Services.Dto;
using System;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class GetAllDocumentTypesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string CodeFilter { get; set; }

        public string DisplayNameEnFilter { get; set; }

        public string DisplayNameViFilter { get; set; }

        public int? IsActiveFilter { get; set; }

    }
}