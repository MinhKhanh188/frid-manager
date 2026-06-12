using Abp.Zero.Ldap.Authentication;
using Abp.Zero.Ldap.Configuration;
using MEFOBASE.Authorization.Users;
using MEFOBASE.MultiTenancy;

namespace MEFOBASE.Authorization.Ldap
{
    public class AppLdapAuthenticationSource : LdapAuthenticationSource<Tenant, User>
    {
        public AppLdapAuthenticationSource(ILdapSettings settings, IAbpZeroLdapModuleConfig ldapModuleConfig)
            : base(settings, ldapModuleConfig)
        {
        }
    }
}