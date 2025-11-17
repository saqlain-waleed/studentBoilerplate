using System.Threading.Tasks;
using studentBoilerplate.Models.TokenAuth;
using studentBoilerplate.Web.Controllers;
using Shouldly;
using Xunit;

namespace studentBoilerplate.Web.Tests.Controllers
{
    public class HomeController_Tests: studentBoilerplateWebTestBase
    {
        [Fact]
        public async Task Index_Test()
        {
            await AuthenticateAsync(null, new AuthenticateModel
            {
                UserNameOrEmailAddress = "admin",
                Password = "123qwe"
            });

            //Act
            var response = await GetResponseAsStringAsync(
                GetUrl<HomeController>(nameof(HomeController.Index))
            );

            //Assert
            response.ShouldNotBeNullOrEmpty();
        }
    }
}