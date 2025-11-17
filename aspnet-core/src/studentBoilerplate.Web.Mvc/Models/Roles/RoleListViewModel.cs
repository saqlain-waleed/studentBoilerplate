using System.Collections.Generic;
using studentBoilerplate.Roles.Dto;

namespace studentBoilerplate.Web.Models.Roles
{
    public class RoleListViewModel
    {
        public IReadOnlyList<PermissionDto> Permissions { get; set; }
    }
}
