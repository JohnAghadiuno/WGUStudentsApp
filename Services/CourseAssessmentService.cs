using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WGUStudentsApp.Models;

namespace WGUStudentsApp.Services
{
    public static class CourseAssessmentService
    {
        public static async Task<List<AcademicCourse>> GetCoursesByTermIdAsync(int termId)
        {
            var db = await DatabaseService.GetDatabaseAsync();
            return await db.Table<AcademicCourse>()
                           .Where(c => c.LinkedTermId == termId)
                           .ToListAsync();
        }

        public static async Task<List<CourseAssessment>> GetAssessmentsByCourseIdAsync(int courseId)
        {
            var db = await DatabaseService.GetDatabaseAsync();
            return await db.Table<CourseAssessment>()
                           .Where(a => a.LinkedCourseId == courseId)
                           .ToListAsync();
        }

        public static async Task SaveCourseAsync(AcademicCourse course)
        {
            var db = await DatabaseService.GetDatabaseAsync();
            await db.InsertOrReplaceAsync(course);
        }

        public static async Task SaveAssessmentAsync(CourseAssessment assessment)
        {
            var db = await DatabaseService.GetDatabaseAsync();
            await db.InsertOrReplaceAsync(assessment);
        }
    }
}
