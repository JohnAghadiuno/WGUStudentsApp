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
    public class TermListViewModel : ObservableObject
    {
        public ObservableCollection<AcademicTerm> AcademicTermsCollection { get; } = new();

        private AcademicTerm _selectedAcademicTerm;
        public AcademicTerm SelectedAcademicTerm
        {
            get => _selectedAcademicTerm;
            set => SetProperty(ref _selectedAcademicTerm, value);
        }

        public Command LoadTermsCommand => new(async () =>
        {
            var db = await DatabaseService.GetDatabaseAsync();
            var terms = await db.Table<AcademicTerm>().ToListAsync();
            AcademicTermsCollection.Clear();
            foreach (var term in terms)
                AcademicTermsCollection.Add(term);
        });

        public Command AddNewAcademicTermCommand => new(async () =>
        {
            var newTerm = new AcademicTerm
            {
                TermTitle = "New Term",
                TermStartDate = DateTime.Today,
                TermEndDate = DateTime.Today.AddMonths(4)
            };

            var db = await DatabaseService.GetDatabaseAsync();
            await db.InsertAsync(newTerm);
            AcademicTermsCollection.Add(newTerm);
        });

        public Command DeleteSelectedAcademicTermCommand => new(async () =>
        {
            if (SelectedAcademicTerm == null) return;

            var db = await DatabaseService.GetDatabaseAsync();
            await db.DeleteAsync(SelectedAcademicTerm);
            AcademicTermsCollection.Remove(SelectedAcademicTerm);
        });

        public Command NavigateToCourseDetailCommand => new(async () =>
        {
            if (SelectedAcademicTerm != null)
            {
                await Shell.Current.GoToAsync("course-detail", new Dictionary<string, object>
            {
                { "SelectedTerm", SelectedAcademicTerm }
            });
            }
        });
    }
}
