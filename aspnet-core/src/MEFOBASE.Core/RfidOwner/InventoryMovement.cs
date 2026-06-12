using System;
using Abp.Domain.Entities;

namespace MEFOBASE.RfidOwner
{
    public class InventoryMovement : Entity<long>
    {
        public string MovementCode { get; set; }
        public long? OrderId { get; set; }
        public int MovementType { get; set; }
        public int Status { get; set; }
        public long? FromOrgId { get; set; }
        public long? ToOrgId { get; set; }
        public long? ExportStaffId { get; set; }
        public long? ImportStaffId { get; set; }
        public string Note { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
