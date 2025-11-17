using System.Collections.Generic;
using studentBoilerplate.Roles.Dto;

namespace studentBoilerplate.Web.Models.Common
{
    public interface IPermissionsEditViewModel
    {
        List<FlatPermissionDto> Permissions { get; set; }
    }
}