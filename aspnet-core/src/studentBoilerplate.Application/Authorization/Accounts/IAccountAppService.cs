using System.Threading.Tasks;
using Abp.Application.Services;
using studentBoilerplate.Authorization.Accounts.Dto;

namespace studentBoilerplate.Authorization.Accounts
{
    public interface IAccountAppService : IApplicationService
    {
        Task<IsTenantAvailableOutput> IsTenantAvailable(IsTenantAvailableInput input);

        Task<RegisterOutput> Register(RegisterInput input);
    }
}
