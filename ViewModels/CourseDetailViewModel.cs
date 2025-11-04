using Microsoft.VisualStudio.PlatformUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WGUStudentsApp.Models;
using WGUStudentsApp.Services;

namespace WGUStudentsApp.ViewModels
{
        [QueryProperty(nameof(SelectedTerm), "SelectedTerm")]
    public class CourseDetailViewModel : ObservableObject
    {
        public AcademicTerm SelectedTerm { get; set; }

        public AcademicCourse EditableCourseDetails { get; set; } = new();

        public List<string> AvailableCourseStatusOptions { get; } = new()
    {
        "In Progress", "Completed", "Dropped", "Plan to Take"
    };

        public ObservableCollection<CourseAssessment> LinkedAssessments { get; } = new();        

        public async Task LoadAssessmentsAsync()
        {
            if (EditableCourseDetails?.CourseId > 0)
            {
                var assessments = await CourseAssessmentService.GetAssessmentsByCourseIdAsync(EditableCourseDetails.CourseId);
                LinkedAssessments.Clear();
                foreach (var a in assessments)
                    LinkedAssessments.Add(a);
            }
        }

        public Command SaveCourseCommand => new(async () =>
        {
            if (string.IsNullOrWhiteSpace(EditableCourseDetails.CourseTitle) ||
                string.IsNullOrWhiteSpace(EditableCourseDetails.InstructorEmailAddress) ||
                !Regex.IsMatch(EditableCourseDetails.InstructorEmailAddress, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                await Application.Current.MainPage.DisplayAlert("Validation Error", "Please enter a valid course title and instructor email.", "OK");
                return;
            }

            EditableCourseDetails.LinkedTermId = SelectedTerm.TermId;
            await CourseAssessmentService.SaveCourseAsync(EditableCourseDetails);

            NotificationService.ScheduleNotification("Course Start", EditableCourseDetails.CourseTitle, EditableCourseDetails.CourseStartDate, EditableCourseDetails.CourseId);
            NotificationService.ScheduleNotification("Course End", EditableCourseDetails.CourseTitle, EditableCourseDetails.CourseEndDate, EditableCourseDetails.CourseId + 1000);
        });

        public Command ShareCourseNotesCommand => new(async () =>
        {
            if (!string.IsNullOrWhiteSpace(EditableCourseDetails.CourseNotes))
            {
                await Share.Default.RequestAsync(new ShareTextRequest
                {
                    Title = "Course Notes",
                    Text = EditableCourseDetails.CourseNotes
                });
            }
        });

        public Command NavigateToAssessmentEditorCommand => new(async () =>
        {
            await Shell.Current.GoToAsync("assessment-editor", new Dictionary<string, object>
        {
            { "LinkedCourse", EditableCourseDetails }
        });
        });
    }

}
