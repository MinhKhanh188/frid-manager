using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.VehicleControlManager.AirTransportPilots.Dtos
{
    public class StatusApprovalCountDto
    {
        public int StatusAll { get; set; }
        public int StatusNotSummit { get; set; }
        public int StatusSummit { get; set; }
        public int StatusApproval { get; set; }
        public int StatusReject { get; set; }

    }
}