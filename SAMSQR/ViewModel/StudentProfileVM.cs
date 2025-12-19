using SAMSQR.Models;

namespace SAMSQR.ViewModel
{
    public class StudentProfileVM
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public string StudentCode { get; set; }
        public string? Department { get; set; }
        public string? Class { get; set; }
        public int WarningCount { get; set; } 
        public int GradeDeduction { get; set; } 
        public string? WarningNote { get; set; }
        public DateTime? LastWarningDate { get; set; }

        public List<StudentCourseVM> Courses { get; set; }
    }
}
