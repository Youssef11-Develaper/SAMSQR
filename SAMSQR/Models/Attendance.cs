using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SAMSQR.Models
{
    public class Attendance
    {
        [Key]
        public int AttendanceId { get; set; }
        public DateTime AttendanceTime { get; set; }
        public AttendanceStatus Status { get; set; } = AttendanceStatus.Absent;

        public int StudentId { get; set; }
        public Student? Student { get; set; }

        public int SessionId { get; set; }
        public Session? Session { get; set; }

    }

    public enum AttendanceStatus
    {
        Absent,
        Present,
        Late,
        Excuted
    }
}
