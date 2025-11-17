using Abp.Application.Services;
using studentBoilerplate.Students.Dtos;
using System;

namespace studentBoilerplate.Students
{
    public interface IStudentsAppService :
        IAsyncCrudAppService<
            StudentsDto,                     // Output DTO
            Guid,                             // Primary Key
            PagedStudentResultRequestDto,     // Paged input
            CreateStudentsDto,                // Create DTO
            UpdateStudentsDto>                // Update DTO
    {
        // Optional custom methods can be defined here
    }
}
