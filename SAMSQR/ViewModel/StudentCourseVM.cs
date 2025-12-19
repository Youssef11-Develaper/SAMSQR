namespace SAMSQR.ViewModel
{
    public class StudentCourseVM
    {
        public int? CourseId { get; set; }
        public string? CourseName { get; set; }

        public int PresentCount { get; set; }
        public int AbsentCount { get; set; }

    }
}
