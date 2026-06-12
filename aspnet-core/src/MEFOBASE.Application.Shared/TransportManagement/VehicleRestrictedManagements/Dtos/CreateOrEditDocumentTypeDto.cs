using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.TransportManagement.VehicleRestrictedManagements.Dtos
{
    public class CreateOrEditDocumentTypeDto : EntityDto<int?>
    {

        [Required]
        [StringLength(DocumentTypeConsts.MaxCodeLength, MinimumLength = DocumentTypeConsts.MinCodeLength)]
        public string Code { get; set; }

        [StringLength(DocumentTypeConsts.MaxDisplayNameEnLength, MinimumLength = DocumentTypeConsts.MinDisplayNameEnLength)]
        public string DisplayNameEn { get; set; }

        [StringLength(DocumentTypeConsts.MaxDisplayNameViLength, MinimumLength = DocumentTypeConsts.MinDisplayNameViLength)]
        public string DisplayNameVi { get; set; }

        public bool IsActive { get; set; }

    }
}