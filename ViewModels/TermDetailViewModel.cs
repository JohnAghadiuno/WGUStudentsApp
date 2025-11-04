using Microsoft.VisualStudio.PlatformUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WGUStudentsApp.Models;
using WGUStudentsApp.Services;

namespace WGUStudentsApp.ViewModels
{
    public class TermDetailViewModel : ObservableObject
    {
        public AcademicTerm SelectedTerm { get; set; }

        public ObservableCollection<AcademicCourse> CoursesInTerm { get; } = new();

        private AcademicCourse _selectedCourse;
        public AcademicCourse SelectedCourse
        {
            get => _selectedCourse;
            set => SetProperty(ref _selectedCourse, value);
        }

        public async Task LoadCoursesAsync()
        {
            var db = await DatabaseService.GetDatabaseAsync();
            var courses = await db.Table<AcademicCourse>()
                                  .Where(c => c.LinkedTermId == SelectedTerm.TermId)
                                  .ToListAsync();

            CoursesInTerm.Clear();
            foreach (var course in courses)
                CoursesInTerm.Add(course);
        }

        public Command AddCourseCommand => new(async () =>
        {
            await Shell.Current.GoToAsync("course-detail", new Dictionary<string, object>
        {
            { "SelectedTerm", SelectedTerm }
        });
        });

        public Command EditCourseCommand => new(async () =>
        {
            if (SelectedCourse != null)
            {
                await Shell.Current.GoToAsync("course-detail", new Dictionary<string, object>
            {
                { "SelectedTerm", SelectedTerm },
                { "EditableCourse", SelectedCourse }
            });
            }
        });
    }
}
