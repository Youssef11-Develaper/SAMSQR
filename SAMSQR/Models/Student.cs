using SAMSQR.Models.Role;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SAMSQR.Models
{
    public class Student
    {
        [Key]
        public int StudentID { get; set; }

        [Required,MaxLength(60)]
        public string FullName { get; set; }
        public string? StudentCode { get; set; }
        public string? QRCode { get; set; }
        public int startYear { get; set; }
        public int WarningCount { get; set; } = 0;
        public int GradeDeduction { get; set; } = 0;
        public string? WarningNote { get; set; }
        public DateTime? LastWarningDate { get; set; }
        public string? UserId {  get; set; }
        [ForeignKey("UserId")]
        public ApplicationUser? user { get; set; }
        
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }

        public ICollection<Attendance>? Attendances { get; set; }

        public int? classId { get; set; }
        public Class? Class { get; set; }
    }
}
