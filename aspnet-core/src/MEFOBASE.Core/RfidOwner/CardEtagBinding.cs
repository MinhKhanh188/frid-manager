using System;
using Abp.Domain.Entities;

namespace MEFOBASE.RfidOwner
{
    public class CardEtagBinding : Entity<long>
    {
        public long CardId { get; set; }
        public string Serial { get; set; }
        public string EtagNumber { get; set; }
        public string Itc { get; set; }
        public string Pid { get; set; }
        public bool IsActive { get; set; }
        public long? BoundBy { get; set; }
        public DateTime BoundAt { get; set; }
        public DateTime? UnboundAt { get; set; }
    }
}
