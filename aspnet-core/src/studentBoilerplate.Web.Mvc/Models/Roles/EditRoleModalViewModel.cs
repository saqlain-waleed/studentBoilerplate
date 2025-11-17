using Abp.AutoMapper;
using studentBoilerplate.Roles.Dto;
using studentBoilerplate.Web.Models.Common;

namespace studentBoilerplate.Web.Models.Roles
{
    [AutoMapFrom(typeof(GetRoleForEditOutput))]
    public class EditRoleModalViewModel : GetRoleForEditOutput, IPermissionsEditViewModel
    {
        public bool HasPermission(FlatPermissionDto permission)
        {
            return GrantedPermissionNames.Contains(permission.Name);
        }
    }
}
