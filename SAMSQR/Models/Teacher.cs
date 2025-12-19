using SAMSQR.Models.Role;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SAMSQR.Models
{
    public class Teacher
    {
        [Key]
        public int TeacherId { get; set; }
        [MaxLength(60),Required]
        public string Name { get; set; }
        public string? TeacherCode { get; set; }
        public TeacherRank? Rank { get; set; }
        public string? UserId { get; set; }
        [ForeignKey("UserId")]
        public ApplicationUser? user { get; set; }


        public ICollection<TeacherCourse>? Courses { get; set; }

        public int DepartmentId { get; set; }
        public Department? Department { get; set; } 

        public enum TeacherRank
        {
            Professor = 1,
            Assistant = 2
        }
    }
}
