namespace MEFOBASE.RfidOwner.Batches.Dto
{
    public class ImportBatchRowDto
    {
        public int RowIndex { get; set; }
        public string Serial { get; set; }
        public string EtagNumber { get; set; }
        public string ErrorReason { get; set; }
        public bool HasError => !string.IsNullOrWhiteSpace(ErrorReason);
    }
}
