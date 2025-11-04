using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WGUStudentsApp.Models
{
    public class AcademicCourse
    {
        [PrimaryKey, AutoIncrement]
        public int CourseId { get; set; }
        public int LinkedTermId { get; set; }

        public string CourseTitle { get; set; }
        public DateTime CourseStartDate { get; set; }
        public DateTime CourseEndDate { get; set; }
        public string CourseStatus { get; set; }

        public string InstructorFullName { get; set; }
        public string InstructorPhoneNumber { get; set; }
        public string InstructorEmailAddress { get; set; }

        public string CourseNotes { get; set; }
    }

}
