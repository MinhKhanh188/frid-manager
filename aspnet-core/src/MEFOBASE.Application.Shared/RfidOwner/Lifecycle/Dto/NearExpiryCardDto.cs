using System;

namespace MEFOBASE.RfidOwner.Lifecycle.Dto
{
    public class NearExpiryCardDto
    {
        public string Serial { get; set; }
        public string EtagNumber { get; set; }
        public string GoodsName { get; set; }
        public string OrgName { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}
