namespace SAMSQR.ViewModel
{
    public class EditStudentVM
    {
        internal int classId;

        public int StudentID { get; internal set; }
        public string FullName { get; internal set; }
        public string? StudentCode { get; internal set; }
        public string Email { get; internal set; }
        public int DepartmentId { get; internal set; }
    }
}
