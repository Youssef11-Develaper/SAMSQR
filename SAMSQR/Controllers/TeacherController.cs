using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QRCoder;
using SAMSQR.Data;
using SAMSQR.Models;
using SAMSQR.Models.Role;
using SAMSQR.ViewModel;
using System.Numerics;
using System.Security.Claims;

namespace SAMSQR.Controllers
{
    //[Authorize(Roles = clsRole.roleTeacher)]
    public class TeacherController : Controller
    {
        private readonly AppDbContext _db;

        public TeacherController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> MyCourse(int? teacherId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var teacher = await _db.Teachers
                                .Include(c => c.Courses)
                                    .ThenInclude(c => c.course)
                                    .ThenInclude(c => c.Class)
                                .Include(c => c.Department)
                                .FirstOrDefaultAsync(s => (teacherId.HasValue && s.TeacherId == teacherId.Value) || (!teacherId.HasValue && s.UserId == userId));

            if (teacher == null)
                return NotFound();

            var currentSemester = await GetCurrentSemester();

            var courses = teacher.Courses
                .Where(c => c.course.Semester == currentSemester)
                .OrderBy(c => c.course.CourseName)
                .ToList();

            return View(teacher);
        }

        [HttpPost]
        public async Task<IActionResult> StartSessionCarni(int sessionId)
        {
            ViewBag.SessionId = sessionId;
            return View();
        }

        public IActionResult OpenCarniScanner(int sessionId)
        {
            var session = _db.Sessions.FirstOrDefault(s => s.SessionId == sessionId && s.Status == SessionStatus.Active);
            if (session == null)
                return NotFound("This session closed");
            ViewBag.SessionId = sessionId;
            return View("StartSessionCarni");
        }


        [HttpPost]
        public async Task<IActionResult> StartSessionMobile(int courseId, int? teacherId)
        {
            var session = new Session
            {
                CourseId = courseId,
                StartTime = DateTime.Now.TimeOfDay,
                Date = DateTime.Today,
                Status = SessionStatus.Active,
                TokenExpiry = DateTime.UtcNow.AddSeconds(30), 
                AllowedLat = 31.3543,
                AllowedLng = 27.2373,
                AllowedRadius = 200
            };

            _db.Sessions.Add(session);
            await _db.SaveChangesAsync();

            await GenerateNewToken(session.SessionId);

            TempData["SessionId"] = session.SessionId;
            return RedirectToAction("ShowDynamicQR", new { sessionId = session.SessionId });
        }
        public async Task<IActionResult> ShowDynamicQR(int sessionId)
        {
            var session = await _db.Sessions.FirstOrDefaultAsync(s => s.SessionId == sessionId && s.Status == SessionStatus.Active);
            if (session == null) return NotFound("The lecture is closed or not fount");

            ViewBag.SessionId = sessionId;
            return View(session);
        }
        public async Task<IActionResult> GetCurrentQR(int sessionId)
        {
            var session = await _db.Sessions.FirstOrDefaultAsync(s => s.SessionId == sessionId);
            if (session == null || session.Status != SessionStatus.Active || session.TokenExpiry < DateTime.UtcNow)
            {
                await GenerateNewToken(sessionId);
                session = await _db.Sessions.FirstOrDefaultAsync(s => s.SessionId == sessionId);
            }

            var qrText = $"SAMSQR:{session.SessionId}:{session.CurrentToken}";

            var qrGenerator = new QRCodeGenerator();
            var qrCodeData = qrGenerator.CreateQrCode(qrText, QRCodeGenerator.ECCLevel.Q);
            var qrCode = new PngByteQRCode(qrCodeData);
            var qrCodeBytes = qrCode.GetGraphic(20);

            return File(qrCodeBytes, "image/png");
        }

        private async Task GenerateNewToken(int sessionId)
        {
            var session = await _db.Sessions.FindAsync(sessionId);
            if (session == null) return;

            session.CurrentToken = Guid.NewGuid().ToString("N").Substring(0, 16);
            session.TokenExpiry = DateTime.UtcNow.AddSeconds(25);
            await _db.SaveChangesAsync();
        }

        [HttpPost]
        public async Task<IActionResult> EndSession(int sessionId)
        {
            var session = await _db.Sessions
                .Include(s => s.Attendances)
                    .ThenInclude(s => s.Student)
                .Include(s => s.Course)
                .FirstOrDefaultAsync(s => s.SessionId == sessionId);
            if (session == null)
                return NotFound();
            session.Status = SessionStatus.Closed;
            session.EndTime = DateTime.Now.TimeOfDay;

            _db.Sessions.Update(session);
            await _db.SaveChangesAsync();

            await IssueAutomaticWarnings(session.CourseId);

            TempData["Message"] = "Session ended succeddfully";
            return RedirectToAction("SessionReport", new { sessionId = session.SessionId });
        }

        public IActionResult OpenScanner(int sessionId)
        {
            ViewBag.SessionId = sessionId;
            return View();
        }
        public async Task<IActionResult> SessionReport(int sessionId)
        {
            var currentSemester = await GetCurrentSemester();

            var session = await _db.Sessions
                .Include(s => s.Course)
                    .ThenInclude(d => d.department)
                    .Include(s => s.Attendances)
                    .ThenInclude(a => a.Student)
                .Where(s => s.Course.Semester == currentSemester)
                .FirstOrDefaultAsync(s => s.SessionId == sessionId);

            if (session == null)
                return NotFound();

            return View(session);
        }

        public async Task<IActionResult> AttendanceReport(int courseId)
        {
            var currentSemester = await GetCurrentSemester();

            var course = await _db.Courses
                .Include(c => c.department)
                .Include(c => c.Class)
                .Include(c => c.Sessions)
                    .ThenInclude(s => s.Attendances)
                    .ThenInclude(a => a.Student)
                .Where(s => s.Semester == currentSemester)
                .FirstOrDefaultAsync(c => c.CourseId == courseId);

            if (course == null) return NotFound();

            var students = await _db.Students
                .Where(s => s.DepartmentId == course.DepartmentId && s.classId == course.classId)
                .ToListAsync();

            var sessions = await _db.Sessions
                .Where(s => s.CourseId == courseId)
                .OrderBy(s => s.Date)
                .Include(s => s.Attendances)
                    .ThenInclude(a => a.Student)
                .ToListAsync();



            var report = new AttendanceReportVm
            {
                CourseName = course.CourseName,
                Sessions = (sessions ?? new List<Session>())
                    .Select(session => new SessionAttendanceVM
                    {
                        Date = session.Date ?? DateTime.MinValue,
                        Students = (students ?? new List<Student>())
                .Select(student => new StudentAttendanceVM
                {
                    StudentName = student.FullName,
                    Status = (session.Attendances ?? new List<Attendance>())
                        .FirstOrDefault(a => a.StudentId == student.StudentID)?.Status
                        ?? AttendanceStatus.Absent,
                    WarningCount = student.WarningCount,
                    GradeDeduction = student.GradeDeduction,
                    WarningNote = student.WarningNote,
                    LastWarningDate = student.LastWarningDate,
                }).ToList()
                    }).ToList()
            };

            return View(report);
        }
        private async Task IssueAutomaticWarnings(int courseId)
        {
            var course = await _db.Courses
                .Include(c => c.department)
                .Include(c => c.Class)
                .FirstOrDefaultAsync(c => c.CourseId == courseId);

            if (course == null) return;

            var students = await _db.Students
                .Where(s => s.DepartmentId == course.DepartmentId && s.classId == course.classId)
                .ToListAsync();

            var sessions = await _db.Sessions
                .Where(s => s.CourseId == courseId && s.Status == SessionStatus.Closed)
                .SelectMany(s => s.Attendances)
                .ToListAsync();

            int totalAttendance = await _db.Sessions
                .CountAsync(s => s.CourseId == courseId && s.Status == SessionStatus.Closed);

            if (totalAttendance == 0) return;

            foreach (var student in students)
            {
                int presentCount = await _db.Attendances
                    .CountAsync(a => a.StudentId == student.StudentID
                                  && a.Session.CourseId == courseId
                                  && a.Status == AttendanceStatus.Present);

                int absentCount = totalAttendance - presentCount;

                if (absentCount >= 5 && student.WarningCount == 0)
                {
                    student.WarningCount = 1;
                    student.GradeDeduction = 10;
                    student.WarningNote = $"First Warning - {absentCount} or more absences";
                    student.LastWarningDate = DateTime.Today;
                }
                else if (absentCount >= 5 && student.WarningCount == 1)
                {
                    student.WarningCount = 2;
                    student.GradeDeduction = 20;
                    student.WarningNote = $"First Warning - {absentCount} or more absences";
                    student.LastWarningDate = DateTime.Today;
                }
            }

            await _db.SaveChangesAsync();
        }
        private async Task<Semester> GetCurrentSemester()
        {
            var setting = await _db.SystemSettings.FirstOrDefaultAsync(s => s.Id == 1);
            return setting?.CurrentSemester ?? Semester.First;
        }
    }
}
