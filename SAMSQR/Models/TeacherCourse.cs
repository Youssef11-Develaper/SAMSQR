using System.ComponentModel.DataAnnotations;

namespace SAMSQR.Models
{
    public class TeacherCourse
    {

        public int courseId { get; set; }
        public Course? course { get; set; }

        public int teacherId { get; set; }
        public Teacher? teacher { get; set; }
    }
}
