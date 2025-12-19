using SAMSQR.Models;
using static SAMSQR.Controllers.TeacherController;

namespace SAMSQR.ViewModel
{
    public class AttendanceReportVm
    {
        public string CourseName { get; set; }
        public List<SessionAttendanceVM> Sessions { get; set; }
    }
}
