using System.Threading.Tasks;
using Abp.Application.Services;
using studentBoilerplate.Sessions.Dto;

namespace studentBoilerplate.Sessions
{
    public interface ISessionAppService : IApplicationService
    {
        Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations();
    }
}
