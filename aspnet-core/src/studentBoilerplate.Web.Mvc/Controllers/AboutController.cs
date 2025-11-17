using Microsoft.AspNetCore.Mvc;
using Abp.AspNetCore.Mvc.Authorization;
using studentBoilerplate.Controllers;

namespace studentBoilerplate.Web.Controllers
{
    [AbpMvcAuthorize]
    public class AboutController : studentBoilerplateControllerBase
    {
        public ActionResult Index()
        {
            return View();
        }
	}
}
