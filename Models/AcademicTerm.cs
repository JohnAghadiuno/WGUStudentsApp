using SQLite;

namespace WGUStudentsApp.Models;

public class AcademicTerm
{
    [PrimaryKey, AutoIncrement]
    public int TermId { get; set; }
    public string TermTitle { get; set; }
    public DateTime TermStartDate { get; set; }
    public DateTime TermEndDate { get; set; }
}
