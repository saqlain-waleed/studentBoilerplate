using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using studentBoilerplate.Configuration;
using studentBoilerplate.Web;

namespace studentBoilerplate.EntityFrameworkCore
{
    /* This class is needed to run "dotnet ef ..." commands from command line on development. Not used anywhere else */
    public class studentBoilerplateDbContextFactory : IDesignTimeDbContextFactory<studentBoilerplateDbContext>
    {
        public studentBoilerplateDbContext CreateDbContext(string[] args)
        {
            var builder = new DbContextOptionsBuilder<studentBoilerplateDbContext>();
            
            /*
             You can provide an environmentName parameter to the AppConfigurations.Get method. 
             In this case, AppConfigurations will try to read appsettings.{environmentName}.json.
             Use Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") method or from string[] args to get environment if necessary.
             https://docs.microsoft.com/en-us/ef/core/cli/dbcontext-creation?tabs=dotnet-core-cli#args
             */
            var configuration = AppConfigurations.Get(WebContentDirectoryFinder.CalculateContentRootFolder());

            studentBoilerplateDbContextConfigurer.Configure(builder, configuration.GetConnectionString(studentBoilerplateConsts.ConnectionStringName));

            return new studentBoilerplateDbContext(builder.Options);
        }
    }
}
