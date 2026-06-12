namespace MEFOBASE.RfidOwner.Batches.Dto
{
    public class ProviderSerialConfigDto
    {
        public long Id { get; set; }
        public long ProviderOrgId { get; set; }
        public long? GoodsId { get; set; }
        public string SerialFrom { get; set; }
        public string SerialTo { get; set; }
        public string Note { get; set; }
    }
}
