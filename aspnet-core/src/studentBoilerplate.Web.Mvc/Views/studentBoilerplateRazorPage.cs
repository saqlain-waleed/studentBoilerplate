using Abp.AspNetCore.Mvc.Views;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Mvc.Razor.Internal;

namespace studentBoilerplate.Web.Views
{
    public abstract class studentBoilerplateRazorPage<TModel> : AbpRazorPage<TModel>
    {
        [RazorInject]
        public IAbpSession AbpSession { get; set; }

        protected studentBoilerplateRazorPage()
        {
            LocalizationSourceName = studentBoilerplateConsts.LocalizationSourceName;
        }
    }
}
