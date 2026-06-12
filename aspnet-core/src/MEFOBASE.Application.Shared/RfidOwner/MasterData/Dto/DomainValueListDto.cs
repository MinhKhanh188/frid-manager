using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.RfidOwner.MasterData.Dto
{
    public class DomainValueListDto : EntityDto<long>
    {
        public string DomainType { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public int SortOrder { get; set; }
        public int Status { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
