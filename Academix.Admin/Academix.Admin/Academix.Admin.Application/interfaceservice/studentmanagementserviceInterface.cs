using Academix.Admin.infrastructure.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using static Academix.Admin.infrastructure.Dto.studentManagementDto;

namespace Academix.Admin.Application.interfaceservice
{
    public interface studentmanagementserviceInterface
    {
        public InsertStudentResponseDTO insert_student(InsertStudentRequestDTO _insertStudentRequestDTO);

        public List<InsertStudentRequestDTO> GetStudentDetails();
        public List<CourseResponseDto> getcourses();
        public List<DepartmentResponseDto> getDepartments(int courseid);

        public int GetTotalStudentsCount();
        public int GetTotalActiveStudentsCount();

        public Boysandgirlscount GetTotalBoysandGirlscount();

        public int getcountnewmonth();
        public responseDto isregnouniqueornot(string regno);

        public InsertStudentResponseDTO updatestudentrecord(InsertStudentRequestDTO _insertStudentRequestDTO);

        public bool Makestudentinactive(string regno);


    }
}
