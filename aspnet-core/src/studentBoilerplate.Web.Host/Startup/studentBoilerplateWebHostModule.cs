using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Abp.Modules;
using Abp.Reflection.Extensions;
using studentBoilerplate.Configuration;

namespace studentBoilerplate.Web.Host.Startup
{
    [DependsOn(
       typeof(studentBoilerplateWebCoreModule))]
    public class studentBoilerplateWebHostModule: AbpModule
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfigurationRoot _appConfiguration;

        public studentBoilerplateWebHostModule(IWebHostEnvironment env)
        {
            _env = env;
            _appConfiguration = env.GetAppConfiguration();
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(studentBoilerplateWebHostModule).GetAssembly());
        }
    }
}
