using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class GetAviationTechnicalCertificateForEditOutput
    {
        public CreateOrEditAviationTechnicalCertificateDto AviationTechnicalCertificate { get; set; }

        public string DocumentTypeDisplayNameEn { get; set; }

        public string VehicleRestrictedManagementVehicleName { get; set; }

    }
}