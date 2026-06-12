using Abp.Authorization;
using MEFOBASE.Authorization.Roles;
using MEFOBASE.Authorization.Users;

namespace MEFOBASE.Authorization
{
    public class PermissionChecker : PermissionChecker<Role, User>
    {
        public PermissionChecker(UserManager userManager)
            : base(userManager)
        {

        }
    }
}
