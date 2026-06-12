using System.Collections.Generic;

namespace MEFOBASE.RfidOwner.Lifecycle.Dto
{
    public class CardLifecycleTraceResultDto
    {
        public CardLifecycleMasterDto Master { get; set; }
        public List<CardLifecycleHistoryItemDto> History { get; set; }
    }
}
