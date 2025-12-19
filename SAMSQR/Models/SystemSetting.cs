using System.ComponentModel.DataAnnotations;

namespace SAMSQR.Models
{
    public class SystemSetting
    {
        [Key]
        public int Id { get; set; }
        public Semester CurrentSemester { get; set; }
        public int AcademicYear { get; set; }
    }
}
