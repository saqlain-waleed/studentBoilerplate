using Abp.AspNetCore;
using Abp.AspNetCore.TestBase;
using Abp.Modules;
using Abp.Reflection.Extensions;
using studentBoilerplate.EntityFrameworkCore;
using studentBoilerplate.Web.Startup;
using Microsoft.AspNetCore.Mvc.ApplicationParts;

namespace studentBoilerplate.Web.Tests
{
    [DependsOn(
        typeof(studentBoilerplateWebMvcModule),
        typeof(AbpAspNetCoreTestBaseModule)
    )]
    public class studentBoilerplateWebTestModule : AbpModule
    {
        public studentBoilerplateWebTestModule(studentBoilerplateEntityFrameworkModule abpProjectNameEntityFrameworkModule)
        {
            abpProjectNameEntityFrameworkModule.SkipDbContextRegistration = true;
        } 
        
        public override void PreInitialize()
        {
            Configuration.UnitOfWork.IsTransactional = false; //EF Core InMemory DB does not support transactions.
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(studentBoilerplateWebTestModule).GetAssembly());
        }
        
        public override void PostInitialize()
        {
            IocManager.Resolve<ApplicationPartManager>()
                .AddApplicationPartsIfNotAddedBefore(typeof(studentBoilerplateWebMvcModule).Assembly);
        }
    }
}