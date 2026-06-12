using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class DocumentTypeDto : EntityDto
    {
        public string Code { get; set; }

        public string DisplayNameEn { get; set; }

        public string DisplayNameVi { get; set; }

        public bool IsActive { get; set; }

    }
}