using System.Threading.Tasks;
using studentBoilerplate.Configuration.Dto;

namespace studentBoilerplate.Configuration
{
    public interface IConfigurationAppService
    {
        Task ChangeUiTheme(ChangeUiThemeInput input);
    }
}
