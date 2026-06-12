using System;
using Abp.Application.Services.Dto;

namespace MEFOBASE.RfidOwner.MasterData.Dto
{
    public class StaffDetailDto : EntityDto<long>
    {
        public string StaffCode { get; set; }
        public string StaffName { get; set; }
        public string Username { get; set; }
        public long? OrgId { get; set; }
        public string OrgName { get; set; }
        public int StaffType { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
