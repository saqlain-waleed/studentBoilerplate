using Abp.AspNetCore.Mvc.Controllers;
using Abp.IdentityFramework;
using Microsoft.AspNetCore.Identity;

namespace studentBoilerplate.Controllers
{
    public abstract class studentBoilerplateControllerBase: AbpController
    {
        protected studentBoilerplateControllerBase()
        {
            LocalizationSourceName = studentBoilerplateConsts.LocalizationSourceName;
        }

        protected void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
