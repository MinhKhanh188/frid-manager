using System;
using Abp.Domain.Entities;

namespace MEFOBASE.RfidOwner
{
    public class DomainValue : Entity<long>
    {
        public string DomainType { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public long? ParentId { get; set; }
        public int SortOrder { get; set; }
        public int Status { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
