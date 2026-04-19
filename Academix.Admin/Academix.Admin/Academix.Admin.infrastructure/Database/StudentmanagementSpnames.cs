using System;
using System.Collections.Generic;
using System.Text;

namespace Academix.Admin.infrastructure.Database
{
    public static class StudentmanagementspNames
    {
        public const string insertstudentrecord = "studentmanagement.insertstudentrecord";
        public const string getStudentDetails = "studentmanagement.getStudentDetails";
        public const string getcourses = "lookup.studentmanagement_getcourses";
        public const string getDepartmentds = "lookup.studentmanagement_getDepartmentds";


        public const string getTotalStudents = "studentmanagement.getTotalStudents";
        public const string getTotalActiveStudents = "studentmanagement.getTotalActiveStudents";
        public const string getTotalBoysorGirlsCount = "studentmanagement.getTotalBoysorGirlsCount";
        public const string getcountnewmonth = "studentmanagement.getcountnewmonth";

        public const string isregnouniqueornot = "studentmanagement.isregnouniqueornot";
        public const string updatestudentrecord = "studentmanagement.updatestudentrecord";
        public const string makestudentinactive = "studentmanagement.makestudentinactive";
    }
}
