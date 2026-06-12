using Abp.Application.Services.Dto;
using System;

namespace MEFOBASE.TransportManagement.Aircrafts.Dtos
{
    public class GetAllAircraftApprovalsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string CodeFilter { get; set; }

        public string NameFilter { get; set; }

        public string ContentFilter { get; set; }

        public string StatusFilter { get; set; }

        public string AircraftRegNoFilter { get; set; }

        public long? SubmitterUserIdFilter { get; set; }

        public long? ApproverUserIdFilter { get; set; }
        public DateTime? MinCreationTimeFilter { get; set; }
        public DateTime? MaxCreationTimeFilter { get; set; }
    }
}