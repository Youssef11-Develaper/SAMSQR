using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SAMSQR.Data;
using SAMSQR.Models;
using SAMSQR.Models.Role;  

public class SeedData
{
    public static async Task Initialize(AppDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        context.Database.EnsureCreated();  

        if (!await roleManager.RoleExistsAsync(clsRole.roleAdmin))
        {
            await roleManager.CreateAsync(new IdentityRole(clsRole.roleAdmin));
        }

        var adminEmail = "admin@university.com"; 
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true  
            };

            var result = await userManager.CreateAsync(adminUser, "Admin123!@1");  

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, clsRole.roleAdmin);
            }
        }

        var setting = await context.SystemSettings.FirstOrDefaultAsync();
        if (setting == null)
        {
            context.SystemSettings.Add(new SystemSetting
            {
                CurrentSemester = Semester.First,
                AcademicYear = DateTime.Now.Year
            });
            await context.SaveChangesAsync();
        }
    }
}