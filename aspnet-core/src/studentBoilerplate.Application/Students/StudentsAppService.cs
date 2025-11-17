using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using studentBoilerplate.Students.Dtos;
using System;
using System.Threading.Tasks;

namespace studentBoilerplate.Students
{
    public class StudentsAppService :
        AsyncCrudAppService<
            Students,
            StudentsDto,
            Guid,
            PagedStudentResultRequestDto,
            CreateStudentsDto,
            UpdateStudentsDto>,
        IStudentsAppService
    {
        public StudentsAppService(IRepository<Students, Guid> repository)
            : base(repository)
        {
        }

        public override Task<StudentsDto> CreateAsync(CreateStudentsDto input)
        {
            return base.CreateAsync(input);
        }

        public override Task DeleteAsync(EntityDto<Guid> input)
        {
            return base.DeleteAsync(input);
        }

        public override Task<PagedResultDto<StudentsDto>> GetAllAsync(PagedStudentResultRequestDto input)
        {
            return base.GetAllAsync(input);
        }

        public override Task<StudentsDto> GetAsync(EntityDto<Guid> input)
        {
            return base.GetAsync(input);
        }

        public override Task<StudentsDto> UpdateAsync(UpdateStudentsDto input)
        {
            return base.UpdateAsync(input);
        }

        // Optional: add custom methods here
    }
}
