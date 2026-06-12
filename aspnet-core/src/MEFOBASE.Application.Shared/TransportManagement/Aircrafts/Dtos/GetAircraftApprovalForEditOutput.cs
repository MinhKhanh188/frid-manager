using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.TransportManagement.Aircrafts.Dtos
{
    public class GetAircraftApprovalForEditOutput
    {
        public CreateOrEditAircraftApprovalDto AircraftApproval { get; set; }

        public string AircraftRegNo { get; set; }

        public string UserName { get; set; }

        public string UserName2 { get; set; }

    }
}