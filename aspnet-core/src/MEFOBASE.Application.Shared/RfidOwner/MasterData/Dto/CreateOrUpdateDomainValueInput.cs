using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.RfidOwner.MasterData.Dto
{
    public class CreateOrUpdateDomainValueInput
    {
        public long? Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string DomainType { get; set; }

        [Required]
        [MaxLength(50)]
        public string Code { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        [MaxLength(100)]
        public string Value { get; set; }

        public int SortOrder { get; set; } = 0;

        [MaxLength(500)]
        public string Description { get; set; }
    }
}
