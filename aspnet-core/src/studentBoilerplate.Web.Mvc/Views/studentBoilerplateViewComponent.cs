using Abp.AspNetCore.Mvc.ViewComponents;

namespace studentBoilerplate.Web.Views
{
    public abstract class studentBoilerplateViewComponent : AbpViewComponent
    {
        protected studentBoilerplateViewComponent()
        {
            LocalizationSourceName = studentBoilerplateConsts.LocalizationSourceName;
        }
    }
}
