using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using studentBoilerplate.MultiTenancy;

namespace studentBoilerplate.Sessions.Dto
{
    [AutoMapFrom(typeof(Tenant))]
    public class TenantLoginInfoDto : EntityDto
    {
        public string TenancyName { get; set; }

        public string Name { get; set; }
    }
}
