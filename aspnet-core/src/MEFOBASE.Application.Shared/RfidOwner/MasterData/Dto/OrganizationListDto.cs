using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.RfidOwner.MasterData.Dto
{
    public class OrganizationListDto : EntityDto<long>
    {
        public string OrgCode { get; set; }
        public string OrgName { get; set; }
        public int OrgType { get; set; }
        public long? ParentOrgId { get; set; }
        public string ParentOrgName { get; set; }
        public string CodePath { get; set; }
        public string ContractNo { get; set; }
        public string ContactName { get; set; }
        public string ContactPhone { get; set; }
        public string Province { get; set; }
        public int Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
