using Abp.Auditing;
using MEFOBASE.Configuration.Dto;

namespace MEFOBASE.Configuration.Tenants.Dto
{
    public class TenantEmailSettingsEditDto : EmailSettingsEditDto
    {
        public bool UseHostDefaultEmailSettings { get; set; }
    }
}