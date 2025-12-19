using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering; 
using Microsoft.EntityFrameworkCore;
using SAMSQR.Data;
using SAMSQR.Models;
using SAMSQR.Models.Role;
using SAMSQR.ViewModel;
using System.Threading.Tasks;
using static SAMSQR.Models.Teacher;

namespace SAMSQR.Controllers
{
    //[Authorize(Roles = clsRole.roleAdmin)]
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;
        //private readonly UserManager<IdentityUser> user;
        //private readonly UserManager<IdentityUser> _userManager;
        //private readonly RoleManager<IdentityRole> _roles;

        public AdminController(AppDbContext db)
        {
            _db = db;
        }
        public void DepartmentList(int? selectId = 0)
        {
            IEnumerable<Department> departments = _db.Departments.ToList();
            ViewBag.DepartmentList = new SelectList(departments, "DepartmentId", "Name", selectId);
        }
        public void TeacherList(int? selectId = 0)
        {
            IEnumerable<Teacher> teachers = _db.Teachers.Where(r => r.Rank == TeacherRank.Professor).ToList();
            ViewBag.TeacherList = new SelectList(teachers, "TeacherId", "Name", selectId);
        }
        public void AssistantList(int? selectId = 0)
        {
            IEnumerable<Teacher> teachers = _db.Teachers.Where(r => r.Rank == TeacherRank.Assistant).ToList();
            ViewBag.AssistantList = new SelectList(teachers, "TeacherId", "Name", selectId);
        }
        public void ClassList(int? selectId = 16)
        {
            IEnumerable<Class> classes = _db.Classes.ToList();
            ViewBag.ClassList = new SelectList(classes, "ClassId", "Name", selectId);
        }
        private IEnumerable<SelectListItem> GetYears4List()
        {
            int currentYear = DateTime.Now.Year;

            var selectListYears = Enumerable.Range(0, 4)
                .Select(i => currentYear - i)
                .Select(y => new SelectListItem
                {
                    Value = y.ToString(),
                    Text = y.ToString()
                }).ToList();

            return selectListYears;
        }

        public async Task<IActionResult> AllSystem()
        {
            var data = await _db.ClassDepartment
                .Include(c => c.Classes)
                .Include(d => d.Department)
                .OrderBy(c => c.ClassId)
                .ToListAsync();
            return View(data);
        }
        public async Task<IActionResult> Students(int CDId)
        {
            var CD = await _db.ClassDepartment
                .Include(c => c.Classes)
                .Include(d => d.Department)
                .FirstOrDefaultAsync(cd => cd.Id == CDId);
            if (CD == null) return NotFound();

            var students = await _db.Students
                .Where(s => s.classId == CD.ClassId && s.DepartmentId == CD.DepartmentId)
                .OrderBy(s => s.FullName)
                .ToListAsync();

            return View(students);
        }

        [HttpGet]
        public IActionResult CreateStudent()
        {
            ViewBag.LastFourYears = GetYears4List();
            DepartmentList();
            ClassList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateStudent(Student student)
        {
            if (ModelState.IsValid)
            {
                var dept = await _db.Departments.FindAsync(student.DepartmentId);
                if (dept == null)
                {
                    ModelState.AddModelError("", "Department not found");
                    return View(student);
                }
                var lastStudent = await _db.Students
                    .Where(s => s.DepartmentId == student.DepartmentId && s.startYear == student.startYear)
                    .OrderByDescending(s => s.StudentID)
                    .FirstOrDefaultAsync();
                int nextNumber = 1;

                if (lastStudent != null && !string.IsNullOrEmpty(lastStudent.StudentCode))
                {
                    var parts = lastStudent.StudentCode.Split('-');

                    if (parts.Length == 3)
                    {
                        nextNumber = int.Parse(parts[0]) + 1;
                    }
                }

                _db.Students.Add(student);
                await _db.SaveChangesAsync();

                var lateStudent = await _db.Students
                    .Where(s => s.DepartmentId == student.DepartmentId && s.startYear == student.startYear)
                    .OrderByDescending(s => s.StudentID)
                    .FirstOrDefaultAsync();
                var generatedCode = $"{nextNumber}-{lateStudent.StudentID}-{dept.Name}{nextNumber}{Random.Shared.Next(1,99)}-{student.startYear.ToString("D5")}";

                student.StudentCode = generatedCode;
                student.QRCode = GenerateQRCodeAsBase64(generatedCode);

                _db.Students.Update(student);
                await _db.SaveChangesAsync();
                return RedirectToAction("AllSystem");
            }
            else
            {
                ViewBag.LastFourYears = GetYears4List();
                DepartmentList(student.DepartmentId);
                ClassList(student.classId);
                return View(student);
            }
        }
        public string GenerateQRCodeAsBase64(string content)
        {
            using (var qrGenerate = new QRCoder.QRCodeGenerator())
            {
                var qrData = qrGenerate.CreateQrCode(content, QRCoder.QRCodeGenerator.ECCLevel.Q);
                var qrCode = new QRCoder.QRCode(qrData);
                using (var bitmap = qrCode.GetGraphic(20))
                {
                    using (var ms = new MemoryStream())
                    {
                        bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                        byte[] byteImage = ms.ToArray();
                        return Convert.ToBase64String(byteImage);
                    }
                }
            }
        }

        // عرض قائمة الطلاب
        public async Task<IActionResult> ManageStudents()
        {
            var students = await _db.Students
                .Include(s => s.Department)
                .Include(s => s.Class)
                .Include(s => s.user)
                .ToListAsync();

            return View(students);
        }

        //// صفحة التعديل (GET) – صفحة كاملة عادية
        //public async Task<IActionResult> EditStudent(int id)
        //{
        //    var student = await _db.Students
        //        .Include(s => s.Department)
        //        .Include(s => s.Class)
        //        .FirstOrDefaultAsync(s => s.StudentID == id);

        //    if (student == null) return NotFound();

        //    var model = new EditStudentVM
        //    {
        //        StudentID = student.StudentID,
        //        FullName = student.FullName,
        //        StudentCode = student.StudentCode,
        //        Email = student.user?.Email ?? "",
        //        DepartmentId = student.DepartmentId,
        //        classId = student.classId ?? 0
        //    };

        //    ViewBag.Departments = await _db.Departments.ToListAsync();
        //    ViewBag.Classes = await _db.Classes.ToListAsync();

        //    return View(model);  // ← View كاملة عادية مع _Layout
        //}

        //// حفظ التعديل (POST)
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> EditStudent(EditStudentVM model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        ViewBag.Departments = await _db.Departments.ToListAsync();
        //        ViewBag.Classes = await _db.Classes.ToListAsync();
        //        return View(model);
        //    }

        //    var student = await _db.Students.FindAsync(model.StudentID);
        //    if (student == null) return NotFound();

        //    student.FullName = model.FullName;
        //    student.StudentCode = model.StudentCode;
        //    student.DepartmentId = model.DepartmentId;
        //    student.classId = model.classId;

        //    if (!string.IsNullOrEmpty(model.Email) && student.UserId != null)
        //    {
        //        var user = await _userManager.FindByIdAsync(student.UserId);
        //        if (user != null)
        //        {
        //            user.Email = model.Email;
        //            user.UserName = model.Email;
        //            await _userManager.UpdateAsync(user);
        //        }
        //    }

        //    await _db.SaveChangesAsync();

        //    TempData["Success"] = "تم تعديل الطالب بنجاح";
        //    return RedirectToAction("ManageStudents");
        //}

        //// الحذف (Ajax بدون View)
        //[HttpPost]
        //public async Task<IActionResult> DeleteStudent(int id)
        //{
        //    var student = await _db.Students.FindAsync(id);
        //    if (student == null) return Json(new { success = false });

        //    if (!string.IsNullOrEmpty(student.UserId))
        //    {
        //        var user = await _userManager.FindByIdAsync(student.UserId);
        //        if (user != null) await _userManager.DeleteAsync(user);
        //    }

        //    _db.Students.Remove(student);
        //    await _db.SaveChangesAsync();

        //    return Json(new { success = true });
        //}
        public IActionResult Teacher()
        {
            var teachers = _db.Teachers.Include(t => t.Department).OrderBy(t => t.Department.Name).ToList();
            return View(teachers);
        }

        [HttpGet]
        public IActionResult CreateTeacher()
        {
            ViewBag.RankList = Enum.GetValues(typeof(TeacherRank))
                .Cast<TeacherRank>()
                .Select(r => new SelectListItem
                {
                    Value = r.ToString(),
                    Text = r.ToString()
                });
            DepartmentList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTeacher(Teacher teacher)
        {
            if (ModelState.IsValid)
            {
                var dept = await _db.Departments.FindAsync(teacher.DepartmentId);
                if (dept == null)
                {
                    ModelState.AddModelError("", "Department not found");
                    return View(teacher);
                }
                string rankCode = teacher.Rank == TeacherRank.Professor ? "PRO" : "ASS";
                int random = Random.Shared.Next(1000, 9999);
                teacher.TeacherCode = $"{dept.Name}-{rankCode}-{random}";

                _db.Teachers.Add(teacher);
                await _db.SaveChangesAsync();

                return RedirectToAction("Teacher");
            }

            DepartmentList(teacher.DepartmentId);
            return View(teacher);
        }

        public async Task<IActionResult> Courses(int CDId)
        {
            var CD = await _db.ClassDepartment
                .Include(c => c.Classes)
                .Include(d => d.Department)
                .FirstOrDefaultAsync(cd => cd.Id == CDId);
            if (CD == null) return NotFound();

            var currentSemester = await GetCurrentSemester();


            var course = await _db.Courses
                .Include(t => t.Teacher)
                    .ThenInclude(t => t.teacher)
                .Where(s => s.classId == CD.ClassId && s.DepartmentId == CD.DepartmentId && s.Semester == currentSemester)
                .OrderBy(t => t.CourseName)
                .ToListAsync();

            return View(course);
        }

        [HttpGet]
        public IActionResult CreateCourse()
        {
            DepartmentList();
            TeacherList();
            AssistantList();
            ClassList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCourse(Course course)
        {
            if (ModelState.IsValid)
            {
                _db.Courses.Add(course);
                await _db.SaveChangesAsync();
                var selectTeacherId = new List<int>();
                if(course.DocterId.HasValue) selectTeacherId.Add(course.DocterId.Value);
                if(course.Assistant.HasValue) selectTeacherId.Add(course.Assistant.Value);
                foreach(var teacherId in selectTeacherId.Distinct())
                {
                    var teacehrCourse = new TeacherCourse
                    {
                        courseId = course.CourseId,
                        teacherId = teacherId,
                    };
                    _db.TeacherCourse.Add(teacehrCourse);
                }
                await _db.SaveChangesAsync();
                return RedirectToAction("AllSystem");
            }
            DepartmentList(course.DepartmentId);
            TeacherList(course.DocterId);
            AssistantList(course.Assistant);
            ClassList(course.classId);
            return View(course);
        }

        public async Task<IActionResult> Settings()
        {
            var setting = await _db.SystemSettings.FindAsync(1);
            if (setting == null)
            {
                setting = new SystemSetting { Id = 1 };
            }
            return View(setting);
        }

        [HttpPost]
        public async Task<IActionResult> Settings(SystemSetting model)
        {
            var setting = await _db.SystemSettings.FindAsync(1);
            if (setting == null)
            {
                setting = new SystemSetting { Id = 1 };
                _db.SystemSettings.Add(setting);
            }

            setting.CurrentSemester = model.CurrentSemester;
            setting.AcademicYear = model.AcademicYear;

            await _db.SaveChangesAsync();

            TempData["Message"] = "The Term has been successfully changes";
            return RedirectToAction("AllSystem");
        }
        private async Task<Semester> GetCurrentSemester()
        {
            var setting = await _db.SystemSettings.FirstOrDefaultAsync(s => s.Id == 1);
            return setting?.CurrentSemester ?? Semester.First;
        }
    }
}
