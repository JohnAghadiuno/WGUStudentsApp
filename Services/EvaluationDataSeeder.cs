using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WGUStudentsApp.Models;

namespace WGUStudentsApp.Services
{
    public static class EvaluationDataSeeder
    {
        public static async Task SeedAsync(SQLiteAsyncConnection db)
        {
            await db.CreateTableAsync<AcademicTerm>();
            await db.CreateTableAsync<AcademicCourse>();
            await db.CreateTableAsync<CourseAssessment>();

            var term = new AcademicTerm
            {
                TermTitle = "Fall Term 2025",
                TermStartDate = new DateTime(2025, 8, 26),
                TermEndDate = new DateTime(2025, 12, 15)
            };
            await db.InsertAsync(term);

            var course = new AcademicCourse
            {
                LinkedTermId = term.TermId,
                CourseTitle = "Software Engineering Fundamentals",
                CourseStartDate = new DateTime(2025, 8, 26),
                CourseEndDate = new DateTime(2025, 11, 30),
                CourseStatus = "In Progress",
                InstructorFullName = "Anika Patel",
                InstructorPhoneNumber = "555-123-4567",
                InstructorEmailAddress = "anika.patel@strimeuniversity.edu",
                CourseNotes = "Focus on design patterns and maintainable architecture."
            };
            await db.InsertAsync(course);

            var objective = new CourseAssessment
            {
                LinkedCourseId = course.CourseId,
                AssessmentType = "Objective",
                AssessmentTitle = "Midterm Knowledge Check",
                AssessmentStartDate = new DateTime(2025, 9, 15),
                AssessmentEndDate = new DateTime(2025, 9, 15)
            };

            var performance = new CourseAssessment
            {
                LinkedCourseId = course.CourseId,
                AssessmentType = "Performance",
                AssessmentTitle = "Capstone Project Submission",
                AssessmentStartDate = new DateTime(2025, 11, 20),
                AssessmentEndDate = new DateTime(2025, 11, 30)
            };

            await db.InsertAsync(objective);
            await db.InsertAsync(performance);
        }
    }
}
