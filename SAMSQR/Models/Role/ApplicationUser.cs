using Microsoft.AspNetCore.Identity;

namespace SAMSQR.Models.Role
{
    public class ApplicationUser : IdentityUser
    {
        public string? StudentCode { get; set; }
        public string? TeacherCode { get; set; }
    }
}
