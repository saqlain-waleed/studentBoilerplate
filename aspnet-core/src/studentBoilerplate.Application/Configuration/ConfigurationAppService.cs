using System.Threading.Tasks;
using Abp.Authorization;
using Abp.Runtime.Session;
using studentBoilerplate.Configuration.Dto;

namespace studentBoilerplate.Configuration
{
    [AbpAuthorize]
    public class ConfigurationAppService : studentBoilerplateAppServiceBase, IConfigurationAppService
    {
        public async Task ChangeUiTheme(ChangeUiThemeInput input)
        {
            await SettingManager.ChangeSettingForUserAsync(AbpSession.ToUserIdentifier(), AppSettingNames.UiTheme, input.Theme);
        }
    }
}
