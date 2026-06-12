using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.RfidOwner.MasterData.Dto
{
    public class CreateOrUpdateStaffInput
    {
        public long? Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string StaffCode { get; set; }

        [Required]
        [MaxLength(100)]
        public string StaffName { get; set; }

        [Required]
        public int StaffType { get; set; }

        public long? OrgId { get; set; }
        public string Username { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
    }
}
