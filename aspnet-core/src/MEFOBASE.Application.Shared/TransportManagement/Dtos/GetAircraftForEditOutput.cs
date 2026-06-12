using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.TransportManagement.Dtos
{
    public class GetAircraftForEditOutput
    {
        public CreateOrEditAircraftDto Aircraft { get; set; }

        public string AircraftTypeAircraftTypeName { get; set; }

        public string ExploitationTypeNameVi { get; set; }

        public string AirlineName { get; set; }

    }
}