using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WGUStudentsApp.Models
{
    public class CourseAssessment
    {
        [PrimaryKey, AutoIncrement]
        public int AssessmentId { get; set; }
        public int LinkedCourseId { get; set; }

        public string AssessmentType { get; set; } // "Performance" or "Objective"
        public string AssessmentTitle { get; set; }
        public DateTime AssessmentStartDate { get; set; }
        public DateTime AssessmentEndDate { get; set; }
    }
}
