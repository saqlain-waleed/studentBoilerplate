using Abp.Application.Services;
using studentBoilerplate.MultiTenancy.Dto;

namespace studentBoilerplate.MultiTenancy
{
    public interface ITenantAppService : IAsyncCrudAppService<TenantDto, int, PagedTenantResultRequestDto, CreateTenantDto, TenantDto>
    {
    }
}

