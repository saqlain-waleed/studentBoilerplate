using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace studentBoilerplate.Students.Dtos
{
    [AutoMapFrom(typeof(Students))]
    [AutoMapTo(typeof(Students))]

    public class UpdateStudentsDto : EntityDto<Guid>
    {

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FatherName { get; set; }
        public DateTime DateOfBirth { get; set; }

        public string Clas { get; set; }
        public string Section { get; set; }
        public string RollNumber { get; set; }

        public string Email { get; set; }
        public string PhoneNumber { get; set; }

        public string HomeAddress { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string PostalCode { get; set; }

        public string GuardianName { get; set; }
        public string GuardianPhone { get; set; }

        public double MatricMarks { get; set; }
        public double IntermediateMarks { get; set; }
        public string PreviousSchool { get; set; }

        public string CNIC { get; set; }
        public string FamilyIncome { get; set; }
        public string MedicalHistory { get; set; }

        public bool IsActive { get; set; }

    }
}
