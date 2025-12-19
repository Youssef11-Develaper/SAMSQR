namespace SAMSQR.Models
{
    public class ClassDepartment
    {
        public int Id { get; set; }

        public int ClassId { get; set; }
        public Class? Classes { get; set; }

        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
    }
}
