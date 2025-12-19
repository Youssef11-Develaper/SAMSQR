using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SAMSQR.Data;
using SAMSQR.Models;
using SAMSQR.Models.Role;
using SAMSQR.ViewModel;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly AppDbContext _context;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        AppDbContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _context = context;
    }
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterVM model)
    {
        if (!ModelState.IsValid) return View(model);

        if (model.Role == clsRole.roleAdmin)
        {
            ModelState.AddModelError("", "New admin registration is not possible; please use the saved email address!");
            return View(model);
        }


        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.StudentCode == model.Code);

        if (student != null)
        {
            if (!string.IsNullOrEmpty(student.UserId))
            {
                ModelState.AddModelError("", "This student already has an account.");
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Code,
                Email = $"{model.Code}@university.local"
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors)
                    ModelState.AddModelError("", e.Description);
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, clsRole.roleStudent);

            student.UserId = user.Id;
            _context.Update(student);
            await _context.SaveChangesAsync();

            await _signInManager.SignInAsync(user, false);

            return RedirectToAction("MyProfile", "Student");
        }

        var teacher = await _context.Teachers
            .FirstOrDefaultAsync(t => t.TeacherCode == model.Code);

        if (teacher != null)
        {
            if (!string.IsNullOrEmpty(teacher.UserId))
            {
                ModelState.AddModelError("", "This teacher already has an account.");
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Code,
                Email = $"{model.Code}@university.local"
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors)
                    ModelState.AddModelError("", e.Description);
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, clsRole.roleTeacher);

            teacher.UserId = user.Id;
            _context.Update(teacher);
            await _context.SaveChangesAsync();

            await _signInManager.SignInAsync(user, false);

            return RedirectToAction("MyCourse", "Teacher");
        }

        ModelState.AddModelError("", "Invalid code.");
        return View(model);
    }
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginVM model)
    {
        if (!ModelState.IsValid) return View(model);

        // نستخدم UserName = Code
        var result = await _signInManager.PasswordSignInAsync(
            model.Code,        
            model.Password,
            model.RememberMe,
            lockoutOnFailure: false);

        if (result.Succeeded)
        {
            // Redirect حسب الدور
            var user = await _userManager.FindByNameAsync(model.Code);

            if (await _userManager.IsInRoleAsync(user, "Student"))
                return RedirectToAction("MyProfile", "Student");

            if (await _userManager.IsInRoleAsync(user, "Teacher"))
                return RedirectToAction("MyCourse", "Teacher");

            return RedirectToAction("AllSystem", "Admin");
        }

        ModelState.AddModelError("", "Invalid credentials.");
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Login", "Account");
    }
}