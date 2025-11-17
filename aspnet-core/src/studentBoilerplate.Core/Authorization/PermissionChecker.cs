using Abp.Authorization;
using studentBoilerplate.Authorization.Roles;
using studentBoilerplate.Authorization.Users;

namespace studentBoilerplate.Authorization
{
    public class PermissionChecker : PermissionChecker<Role, User>
    {
        public PermissionChecker(UserManager userManager)
            : base(userManager)
        {
        }
    }
}
