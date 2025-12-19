using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SAMSQR.Models
{
    public class Session
    {
        [Key]
        public int SessionId { get; set; }
        public DateTime? Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public SessionStatus Status { get; set; }

        public int CourseId { get; set; }
        public Course? Course { get; set; }

        public ICollection<Attendance>? Attendances { get; set; }
        public string? CurrentToken { get; set; }
        public DateTime TokenExpiry { get; set; }
        public double? AllowedLat { get; set; }            
        public double? AllowedLng { get; set; }
        public double AllowedRadius { get; set; } = 200;   

    }
    public enum SessionStatus
    {
        Pending,
        Active,
        Closed
    }
}
