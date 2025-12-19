using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SAMSQR.Data;
using SAMSQR.Models;
using System.Security.Claims;

namespace SAMSQR.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly AppDbContext _db;

        public AttendanceController(AppDbContext db)
        {
            _db = db;
        }
        [HttpPost("scanCarnia")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> ScanStudentQR([FromBody] ScanRequest request)
        {
            var session = await _db.Sessions
                .Include(s => s.Course)
                    .ThenInclude(c => c.department)
                .FirstOrDefaultAsync(s => s.SessionId == request.SessionId && s.Status == SessionStatus.Active);

            if (session == null)
                return BadRequest(new { message = "Invalid session." });

            var qrParts = request.QrContent.Split('-');
            if (qrParts.Length < 3)
                return BadRequest(new { message = "Invalid QR format." });

            var studentId = int.Parse(qrParts[1]);

            var student = await _db.Students
                .Include(s => s.Department)
                .FirstOrDefaultAsync(s => s.StudentID == studentId);

            if (student == null)
                return NotFound(new { message = "Student not found." });

            if (student.DepartmentId != session.Course.DepartmentId ||
                student.classId != session.Course.classId)
                return BadRequest(new { message = "Student does not belong to this course." });

            var existing = await _db.Attendances
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.StudentId == student.StudentID
                                       && a.SessionId == session.SessionId);

            if (existing != null)
            {
                return Ok(new
                {
                    message = $"{student.FullName} already marked present.",
                    alreadyPresent = true
                });
            }

            try
            {
                var attendance = new Attendance
                {
                    StudentId = student.StudentID,
                    SessionId = session.SessionId,
                    Status = AttendanceStatus.Present,
                    AttendanceTime = DateTime.Now
                };

                _db.Attendances.Add(attendance);
                await _db.SaveChangesAsync();

                return Ok(new { message = $"{student.FullName} marked as present." });
            }
            catch (DbUpdateException)
            {
                return Ok(new
                {
                    message = $"{student.FullName} already marked present (auto handled).",
                    autoHandled = true
                });
            }


        }
       
        [HttpPost("scanMobile")]
        [IgnoreAntiforgeryToken] 
        public async Task<IActionResult> ScanQRNpbile([FromBody] ScanRequest request)
        {
            if (string.IsNullOrEmpty(request.QrContent) || !request.QrContent.StartsWith("SAMSQR:"))
                return BadRequest(new { message = "Invalid QR" });

            var parts = request.QrContent.Split(':');
            if (parts.Length != 3) return BadRequest(new { message = "QR format error" });

            if (!int.TryParse(parts[1], out int sessionId))
                return BadRequest(new { message = "Session ID error" });

            var token = parts[2];

            var session = await _db.Sessions
                .Include(s => s.Course)
                .FirstOrDefaultAsync(s => s.SessionId == sessionId
                                      && s.Status == SessionStatus.Active
                                      && s.CurrentToken == token);

            if (session == null)
                return BadRequest(new { message = "The code is expired or invalid!, Try agin" });

            // location
            if (request.Lat.HasValue && request.Lng.HasValue && session.AllowedLat.HasValue)
            {
                var distance = DistanceInMeters(
                    session.AllowedLat.Value, session.AllowedLng.Value,
                    request.Lat.Value, request.Lng.Value);

                if (distance > session.AllowedRadius)
                    return BadRequest(new { message = "You are outside the scope of the lecture" });
            }


            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var student = await _db.Students.FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null) return Unauthorized(new { message = "Login In" });

            var already = await _db.Attendances
                .AnyAsync(a => a.StudentId == student.StudentID && a.SessionId == sessionId);

            if (already)
                return Ok(new { message = "You are already registered", alreadyPresent = true });

            var attendance = new Attendance
            {
                StudentId = student.StudentID,
                SessionId = sessionId,
                Status = AttendanceStatus.Present,
                AttendanceTime = DateTime.Now
            };

            _db.Attendances.Add(attendance);
            await _db.SaveChangesAsync();

            await GenerateNewToken(sessionId);

            return Ok(new { message = $"Your attendance has been registetr {student.FullName}" });
        }
        private async Task GenerateNewToken(int sessionId)
        {
            var session = await _db.Sessions.FindAsync(sessionId);
            if (session != null)
            {
                session.CurrentToken = Guid.NewGuid().ToString("N")[..16];
                session.TokenExpiry = DateTime.UtcNow.AddSeconds(30);
                await _db.SaveChangesAsync();
            }
        }

        private double DistanceInMeters(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371000;
            var dLat = (lat2 - lat1) * Math.PI / 180;
            var dLon = (lon2 - lon1) * Math.PI / 180;
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }



        public class ScanRequest
        {
            public int SessionId { get; set; }
            public string? QrContent { get; set; }
            public double? Lat { get; set; }
            public double? Lng { get; set; }
        }
    }
}