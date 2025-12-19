using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SAMSQR.Data;
using SAMSQR.Models;
using SAMSQR.Models.Role;
using SAMSQR.ViewModel;
using System.Security.Claims;

namespace SAMSQR.Controllers
{
    //[Authorize(Roles = clsRole.roleStudent)]
    public class StudentController : Controller
    {
        private readonly AppDbContext _db;

        public StudentController(AppDbContext db)
        {
            _db = db;
        }
        //[Authorize(Roles = clsRole.roleAdmin)]
        public async Task<IActionResult> MyProfile(int? studentId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var student = await _db.Students
                                .Include(c => c.Department)
                                .Include(c => c.Class)
                                .Include(s => s.Attendances)
                                    .ThenInclude(s => s.Session)
                                    .ThenInclude(c => c.Course)
                                .FirstOrDefaultAsync(s => s.UserId == userId || s.StudentID == studentId);
            
            if(student == null)
                return NotFound();

            var currentSemester = await GetCurrentSemester();

            var courses = await _db.Courses
                .Where(c => c.classId == student.classId && c.DepartmentId == student.DepartmentId && c.Semester == currentSemester)
                .ToListAsync();

            var courseSelect = courses.Select(course =>
            {
                var courseAttendances = _db.Attendances
                    .Include(a => a.Session)
                    .Where(a => a.StudentId == student.StudentID && a.Session.CourseId == course.CourseId)
                    .ToList();

                var totalSessions = _db.Sessions
                    .Count(s => s.CourseId == course.CourseId);

                var presentSessions = courseAttendances
                    .Count(a => a.Status == AttendanceStatus.Present);

                var absentSessions = totalSessions - presentSessions;

                return new StudentCourseVM
                {
                    CourseId = course.CourseId,
                    CourseName = course.CourseName,
                    PresentCount = presentSessions,
                    AbsentCount = absentSessions
                };
            }).ToList();

            var studentProfile = new StudentProfileVM
            {
                StudentId = student.StudentID,
                FullName = student.FullName,
                StudentCode = student.StudentCode,
                Department = student.Department?.Name,
                Class = student.Class?.Name,
                Courses = courseSelect,
                WarningCount = student.WarningCount,
                GradeDeduction = student.GradeDeduction,
                WarningNote = student.WarningNote,
                LastWarningDate = student.LastWarningDate
            };
            
            return View(studentProfile);
        }

        public IActionResult ScanAttendance()
        {
            return View();
        }

        public async Task<IActionResult> CourseDetails(int studentId, int courseId)
        {
            var sessions = await _db.Sessions
                .Where(s => s.CourseId == courseId)
                .Include(s => s.Attendances)
                .ToListAsync();
            var VM = sessions.Select(s => new StudentCourseDay
            {
                Date = s.Date,
                Status = s.Attendances.FirstOrDefault(a => a.StudentId == studentId)?.Status ?? AttendanceStatus.Absent
            }).ToList();
            return View(VM);
        }
        private async Task<Semester> GetCurrentSemester()
        {
            var setting = await _db.SystemSettings.FirstOrDefaultAsync(s => s.Id == 1);
            return setting?.CurrentSemester ?? Semester.First;
        }
    }
}
