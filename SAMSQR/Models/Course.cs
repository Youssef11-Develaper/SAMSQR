using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SAMSQR.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }
        [Required, MaxLength(50)]
        public string CourseName { get; set; }
        [Required, MaxLength(50)]
        public string CourseCode { get; set; }

        public Semester Semester { get; set; }

        public ICollection<Session>? Sessions { get; set; }

        public ICollection<TeacherCourse>? Teacher { get; set; }

        public int DepartmentId { get; set; }
        public Department? department { get; set; } 

        public int? classId { get; set; }
        public Class? Class { get; set; }

        [NotMapped]
        [Display(Name = "Docter")]
        public int? DocterId { get; set; }

        [NotMapped]
        [Display(Name = "Assistants")]
        public int? Assistant { get; set; }
    }
}
