using System;
using Abp.Domain.Entities;

namespace MEFOBASE.RfidOwner
{
    public class InventoryOrder : Entity<long>
    {
        public string OrderCode { get; set; }
        public int OrderType { get; set; }
        public int Status { get; set; }
        public long? FromOrgId { get; set; }
        public long? ToOrgId { get; set; }
        public int TotalQuantity { get; set; }
        public long? CreatedBy { get; set; }
        public long? ApprovedBy { get; set; }
        public long? CompletedBy { get; set; }
        public long? ReasonId { get; set; }
        public string Note { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
