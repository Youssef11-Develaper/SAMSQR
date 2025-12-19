using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SAMSQR.Models;
using SAMSQR.Models.Role;

namespace SAMSQR.Data
{

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<Admin> Admins { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<Teacher> Teachers { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Class> Classes { get; set; }
    public DbSet<ClassDepartment> ClassDepartment { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<Attendance> Attendances { get; set; }
    public DbSet<TeacherCourse> TeacherCourse { get; set; }
    public DbSet<SystemSetting> SystemSettings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
            modelBuilder.Entity<TeacherCourse>()
                    .HasKey(tc => new
                    {
                        tc.courseId,
                        tc.teacherId
                    });
            modelBuilder.Entity<TeacherCourse>()
                .HasOne(tc => tc.course)
                .WithMany(c => c.Teacher)
                .HasForeignKey(tc => tc.courseId);
            modelBuilder.Entity<TeacherCourse>()
                .HasOne(tc => tc.teacher)
                .WithMany(c => c.Courses)
                .HasForeignKey(tc => tc.teacherId);

        modelBuilder.Entity<Attendance>()
            .HasOne(a => a.Student)
            .WithMany(s => s.Attendances)
            .HasForeignKey(a => a.StudentId)
            .OnDelete(DeleteBehavior.Restrict); // NOT Cascade

        modelBuilder.Entity<Attendance>()
            .HasOne(a => a.Session)
            .WithMany(s => s.Attendances)
            .HasForeignKey(a => a.SessionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Course>()
            .HasOne(a => a.department)
            .WithMany(s => s.Courses)
            .HasForeignKey(a => a.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Attendance>()
            .HasIndex(a => new { a.StudentId, a.SessionId })
            .IsUnique(); // becouse doplicate

            modelBuilder.Entity<IdentityRole>().HasData(
                new IdentityRole()
                {
                    Id = "8769eeb0-7425-4d15-8918-e89327558979",
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    ConcurrencyStamp = "8dd7e666-0557-458b-90fd-722543483429"
                },
                new IdentityRole()
                {
                    Id = "2f505d07-08ab-439e-9b4f-1f0166cf6271",
                    Name = "Student",
                    NormalizedName = "STUDENT",
                    ConcurrencyStamp = "59999d29-ce6e-4952-8438-e37cae0c241b"
                },
                new IdentityRole()
                {
                    Id = "3r696d07-07cb-458e-9v3f-1t0611ef6271",
                    Name = "Teacher",
                    NormalizedName = "TEACHER",
                    ConcurrencyStamp = "54444v39-dfve-49f5-3179-e48hyt0c241b"
                });
            base.OnModelCreating(modelBuilder);
        }
}

}