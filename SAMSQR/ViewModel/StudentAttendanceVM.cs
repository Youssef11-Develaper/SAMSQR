using SAMSQR.Models;

namespace SAMSQR.ViewModel
{
    public class StudentAttendanceVM
    {
        public string StudentName { get; set; }
        public AttendanceStatus Status { get; set; }

        public int WarningCount { get; set; } 
        public int GradeDeduction { get; set; }
        public string? WarningNote { get; set; }
        public DateTime? LastWarningDate { get; set; }
    }
}
