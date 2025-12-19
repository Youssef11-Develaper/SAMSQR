namespace SAMSQR.ViewModel
{
    public class SessionAttendanceVM
    {
        public DateTime Date { get; set; }
        public int PresentCount { get; set; }
        public List<StudentAttendanceVM> Students { get; set; }
    }
}
