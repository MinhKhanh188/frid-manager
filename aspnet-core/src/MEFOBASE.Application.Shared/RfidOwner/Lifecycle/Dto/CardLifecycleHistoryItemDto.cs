using System;

namespace MEFOBASE.RfidOwner.Lifecycle.Dto
{
    public class CardLifecycleHistoryItemDto
    {
        public short? OldStatus { get; set; }
        public short NewStatus { get; set; }
        public DateTime ChangedAt { get; set; }
        public string ChangedByName { get; set; }
        public long? RefOrderId { get; set; }
        public long? RefMovementId { get; set; }
    }
}
