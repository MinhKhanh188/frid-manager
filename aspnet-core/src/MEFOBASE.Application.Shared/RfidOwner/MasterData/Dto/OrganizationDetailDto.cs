using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.RfidOwner.MasterData.Dto
{
    public class OrganizationDetailDto : EntityDto<long>
    {
        public string OrgCode { get; set; }
        public string OrgName { get; set; }
        public int OrgType { get; set; }
        public long? ParentOrgId { get; set; }
        public string ParentOrgName { get; set; }
        public string CodePath { get; set; }
        public string ContractNo { get; set; }
        public DateTime? ContractDate { get; set; }
        public string ContactName { get; set; }
        public string ContactPhone { get; set; }
        public string ContactEmail { get; set; }
        public string Province { get; set; }
        public string District { get; set; }
        public string AddressLine { get; set; }
        public int Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
