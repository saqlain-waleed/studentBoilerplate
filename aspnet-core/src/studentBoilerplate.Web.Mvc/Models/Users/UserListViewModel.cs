using System.Collections.Generic;
using studentBoilerplate.Roles.Dto;

namespace studentBoilerplate.Web.Models.Users
{
    public class UserListViewModel
    {
        public IReadOnlyList<RoleDto> Roles { get; set; }
    }
}
