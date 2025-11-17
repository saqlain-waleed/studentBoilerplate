using Abp.Application.Services.Dto;
using Microsoft.AspNetCore.Mvc;
using studentBoilerplate.Controllers;
using studentBoilerplate.Students;
using studentBoilerplate.Students.Dtos;
using System;
using System.Threading.Tasks;

namespace studentBoilerplate.Web.Controllers
{
    [Route("Students")]
    public class StudentsController : studentBoilerplateControllerBase
    {
        private readonly IStudentsAppService _studentsAppService;

        public StudentsController(IStudentsAppService studentsAppService)
        {
            _studentsAppService = studentsAppService;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {

            var result = await _studentsAppService.GetAllAsync(new PagedStudentResultRequestDto());

            return View(result.Items);
        }

        [HttpGet("Create")]
        public async Task<IActionResult> Create()
        {
            return View();

        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create(CreateStudentsDto input)
        {
            if (!ModelState.IsValid)
                return View(input);

            await _studentsAppService.CreateAsync(input);
            return RedirectToAction("Index");
            

        }

        [HttpGet("Edit")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var dto = await _studentsAppService.GetAsync(new EntityDto<Guid>(id));

            var updateDto = new UpdateStudentsDto
            {
                Id = dto.Id,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                FatherName = dto.FatherName,
                DateOfBirth = dto.DateOfBirth,
                Clas = dto.Clas,
                Section = dto.Section,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                HomeAddress = dto.HomeAddress,
                City = dto.City,
                Country = dto.Country,
                PostalCode = dto.PostalCode,
                GuardianName = dto.GuardianName,
                GuardianPhone = dto.GuardianPhone,
                MatricMarks = dto.MatricMarks,
                IntermediateMarks = dto.IntermediateMarks,
                PreviousSchool = dto.PreviousSchool,
                //CNIC = dto.CNIC,
                //FamilyIncome = dto.FamilyIncome,
                //MedicalHistory = dto.MedicalHistory,
                IsActive = dto.IsActive
            };

            return View(updateDto);
        }



        [HttpPost("Edit")]
        public async Task<IActionResult> Edit(UpdateStudentsDto input)
        {
            if (!ModelState.IsValid)
                return View(input);

            await _studentsAppService.UpdateAsync(input);

            return RedirectToAction("Index");
        }


    }
}
