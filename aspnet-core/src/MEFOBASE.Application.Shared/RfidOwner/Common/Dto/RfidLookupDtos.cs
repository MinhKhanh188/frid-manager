using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.RfidOwner.Common.Dto
{
    public class OrganizationLookupDto : EntityDto<long>
    {
        public string OrgCode { get; set; }
        public string OrgName { get; set; }
        public int OrgType { get; set; }
        public long? ParentOrgId { get; set; }
        public string CodePath { get; set; }
    }

    public class GoodsGroupLookupDto : EntityDto<long>
    {
        public string GoodsGroupCode { get; set; }
        public string GoodsGroupName { get; set; }
    }

    public class GoodsLookupDto : EntityDto<long>
    {
        public string GoodsCode { get; set; }
        public string GoodsName { get; set; }
        public long GoodsGroupId { get; set; }
    }

    public class DomainValueLookupDto : EntityDto<long>
    {
        public string DomainType { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
    }
}
