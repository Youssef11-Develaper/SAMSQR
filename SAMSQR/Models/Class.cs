using System.ComponentModel.DataAnnotations;

namespace SAMSQR.Models
{
    public class Class
    {
        [Key]
        public int ClassId { get; set; }
        [Required,MaxLength(20)]
        public string Name { get; set; }

        public ICollection<Course>? courses { get; set; }
        public ICollection<Student>? students { get; set; }
        public ICollection<ClassDepartment>? departments { get; set; }
    }
}
