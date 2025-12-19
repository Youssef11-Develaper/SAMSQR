using System.ComponentModel.DataAnnotations;

namespace SAMSQR.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required,MaxLength(50)]
        public string Name { get; set; }

        public ICollection<Student>? Students { get; set; }
        public ICollection<Teacher>? Teachers { get; set; }
        public ICollection<Course>? Courses { get; set; }
        public ICollection<ClassDepartment>? Classes { get; set; }
    }
}
