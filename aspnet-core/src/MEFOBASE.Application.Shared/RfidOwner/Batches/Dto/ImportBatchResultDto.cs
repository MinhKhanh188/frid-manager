namespace MEFOBASE.RfidOwner.Batches.Dto
{
    public class ImportBatchResultDto
    {
        public bool Success { get; set; }
        public int TotalRows { get; set; }
        public int ErrorCount { get; set; }
        public string ErrorFileToken { get; set; } // filled when Success=false
        public string BatchCode { get; set; }       // filled when Success=true
        public string Message { get; set; }
    }
}
