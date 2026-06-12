using System;
using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.RfidOwner.MasterData.Dto
{
    public class CreateOrUpdateOrganizationInput
    {
        public long? Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string OrgCode { get; set; }

        [Required]
        [MaxLength(200)]
        public string OrgName { get; set; }

        [Required]
        public int OrgType { get; set; }

        public long? ParentOrgId { get; set; }
        public string ContractNo { get; set; }
        public DateTime? ContractDate { get; set; }
        public string ContactName { get; set; }
        public string ContactPhone { get; set; }
        public string ContactEmail { get; set; }
        public string Province { get; set; }
        public string District { get; set; }
        public string AddressLine { get; set; }
    }
}
