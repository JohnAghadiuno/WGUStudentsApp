using Microsoft.VisualStudio.PlatformUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WGUStudentsApp.Models;
using WGUStudentsApp.Services;

namespace WGUStudentsApp.ViewModels
{
        [QueryProperty(nameof(LinkedCourse), "LinkedCourse")]
    public class AssessmentEditorViewModel : ObservableObject
    {
        public AcademicCourse LinkedCourse { get; set; }

        public CourseAssessment EditableAssessmentDetails { get; set; } = new();

        public List<string> AvailableAssessmentTypes { get; } = new()
    {
        "Performance", "Objective"
    };

        public Command SaveAssessmentCommand => new(async () =>
        {
            if (string.IsNullOrWhiteSpace(EditableAssessmentDetails.AssessmentTitle))
            {
                await Application.Current.MainPage.DisplayAlert("Validation Error", "Assessment title is required.", "OK");
                return;
            }

            EditableAssessmentDetails.LinkedCourseId = LinkedCourse.CourseId;
            await CourseAssessmentService.SaveAssessmentAsync(EditableAssessmentDetails);

            NotificationService.ScheduleNotification($"{EditableAssessmentDetails.AssessmentType} Start",
                EditableAssessmentDetails.AssessmentTitle,
                EditableAssessmentDetails.AssessmentStartDate,
                EditableAssessmentDetails.AssessmentId);

            NotificationService.ScheduleNotification($"{EditableAssessmentDetails.AssessmentType} End",
                EditableAssessmentDetails.AssessmentTitle,
                EditableAssessmentDetails.AssessmentEndDate,
                EditableAssessmentDetails.AssessmentId + 1000);

            await Shell.Current.GoToAsync(".."); // Navigate back
        });

        public Command DeleteAssessmentCommand => new(async () =>
        {
            if (EditableAssessmentDetails.AssessmentId > 0)
            {
                var db = await DatabaseService.GetDatabaseAsync();
                await db.DeleteAsync(EditableAssessmentDetails);
                EditableAssessmentDetails = new CourseAssessment();
                await Shell.Current.GoToAsync("..");
            }
        });
    }
}
