using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.VehicleControlManager.Dtos
{
    public class GetAirTransportPilotForEditOutput
    {
        public CreateOrEditAirTransportPilotDto AirTransportPilot { get; set; }

        public string CountryNameVi { get; set; }

    }
}