using System;
using Abp.Domain.Entities;

namespace MEFOBASE.RfidOwner
{
    public class Staff : Entity<long>
    {
        public string StaffCode { get; set; }
        public string StaffName { get; set; }
        public string Username { get; set; }
        public long? OrgId { get; set; }
        public int StaffType { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
