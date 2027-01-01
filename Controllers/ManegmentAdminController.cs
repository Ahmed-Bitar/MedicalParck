using System.Net.Mail;
using MedicalPark.Dbcontext;
using MedicalPark.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace MedicalPark.Controllers
{
    [Authorize(Roles = "Hospital Manager")]
    public class ManegmentAdminController : Controller
    {
        private readonly EmailVerificationService _emailService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<AccountController> _logger;
        private readonly HospitalDbContext _context;
        private static readonly TimeSpan CodeValidityDuration = TimeSpan.FromMinutes(1.5);

        public ManegmentAdminController(
            HospitalDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<AccountController> logger,
            EmailVerificationService mailService)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _logger = logger;
            _emailService = mailService;
        }

        [HttpGet]
        public IActionResult SendVerificationCodeForAdmin()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SendVerificationCodeForAdmin(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
            {
                return Json(new { success = false, message = "Invalid email address." });
            }

            email = email.Trim();
            var existingUser = await _userManager.FindByEmailAsync(email);
            if (existingUser != null)
            {
                _logger.LogWarning("Attempt to send verification code to existing email: {Email}", email);
                return Json(new { success = false, message = "This email is already associated with an account." });
            }

            var adminCode = GenerateVerificationCode();
            var managerCode = GenerateVerificationCode();
            var codeGeneratedTime = DateTime.UtcNow;

            bool adminEmailSent = await _emailService.SendVerificationEmail(email, adminCode);
            bool managerEmailSent = await _emailService.SendVerificationEmail("ahmad.w.bitar@gmail.com", managerCode);

            if (adminEmailSent && managerEmailSent)
            {
                HttpContext.Session.SetString("AdminEmail", email);
                HttpContext.Session.SetString("AdminVerificationCode", adminCode);
                HttpContext.Session.SetString("ManagerVerificationCodeAdmin", managerCode);
                HttpContext.Session.SetString("CodeGeneratedTimeAdmin", codeGeneratedTime.ToString("O"));

                return Json(new
                {
                    success = true,
                    message = "Verification codes sent successfully.",
                    redirectUrl = Url.Action("VerifyAdminCodes", "ManegmentAdmin")
                });
            }

            return Json(new { success = false, message = "Failed to send verification code." });
        }

        [HttpGet]
        public IActionResult VerifyAdminCodes()
        {
            return View();
        }

        [HttpPost]
        public IActionResult VerifyAdminCodes(string adminCode, string managerCode)
        {
            var savedAdminCode = HttpContext.Session.GetString("AdminVerificationCode");
            var savedManagerCode = HttpContext.Session.GetString("ManagerVerificationCodeAdmin");
            var generatedAtValue = HttpContext.Session.GetString("CodeGeneratedTimeAdmin");

            if (string.IsNullOrWhiteSpace(savedAdminCode) ||
                string.IsNullOrWhiteSpace(savedManagerCode) ||
                !DateTime.TryParse(generatedAtValue, null, System.Globalization.DateTimeStyles.RoundtripKind, out var codeGeneratedTime))
            {
                return Json(new { success = false, message = "Verification code has expired or is invalid." });
            }

            if (DateTime.UtcNow - codeGeneratedTime > CodeValidityDuration)
            {
                return Json(new { success = false, message = "Verification code has expired." });
            }

            if (adminCode == savedAdminCode && managerCode == savedManagerCode)
            {
                HttpContext.Session.Remove("AdminVerificationCode");
                HttpContext.Session.Remove("ManagerVerificationCodeAdmin");
                HttpContext.Session.Remove("CodeGeneratedTimeAdmin");

                return Json(new
                {
                    success = true,
                    message = "Verification successful.",
                    redirectUrl = Url.Action(nameof(RegisterAdmin), "ManegmentAdmin")
                });
            }

            return Json(new { success = false, message = "Invalid verification code(s)." });
        }

        [HttpGet]
        public IActionResult RegisterAdmin()
        {
            LoadViewBags();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RegisterAdmin(AdminRegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new Admin
                {
                    Name = model.FullName,
                    UserName = model.FullName.Replace(" ", ""),
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    UserType = "Admin",
                    Gender = model.Gender,
                    Type = model.Type,
                    Department = model.Department
                };

                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    string roleName = "Admin";
                    if (!await _roleManager.RoleExistsAsync(roleName))
                    {
                        await _roleManager.CreateAsync(new ApplicationRole(roleName));
                    }

                    await _userManager.AddToRoleAsync(user, roleName);
                    return RedirectToAction("Index", "UserManegment");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            HttpContext.Session.SetString("AdminEmail", model.Email ?? string.Empty);
            LoadViewBags();
            ViewBag.email = model.Email;
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> EditAdmin(int id)
        {
            var admin = await _context.Managements.FindAsync(id);
            if (admin == null)
            {
                return NotFound("Admin not found.");
            }

            LoadViewBags();
            var vm = new AdminEditViewModel
            {
                Id = admin.Id,
                Name = admin.Name,
                Email = admin.Email ?? string.Empty,
                PhoneNumber = admin.PhoneNumber ?? string.Empty,
                Gender = admin.Gender,
                Department = admin.Department,
                Type = admin.Type
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAdmin(int id, AdminEditViewModel model)
        {
            var admin = await _context.Managements.FindAsync(id);
            if (admin == null)
            {
                return NotFound("Admin not found.");
            }

            if (!ModelState.IsValid)
            {
                LoadViewBags();
                return View(model);
            }

            admin.Name = model.Name;
            admin.Gender = model.Gender;
            admin.Type = model.Type;
            admin.Department = model.Department;
            admin.Email = model.Email;
            admin.PhoneNumber = model.PhoneNumber;
            admin.UserName = model.Name.Replace(" ", "");
            admin.UserType = "Admin";

            _context.Update(admin);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "UserManegment");
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var management = await _context.Managements.FindAsync(id);
            if (management == null)
            {
                return NotFound("Management not found.");
            }

            return View(management);
        }

        private string GenerateVerificationCode()
        {
            return Random.Shared.Next(100000, 999999).ToString();
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                email = email.Trim();
                var addr = new MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void LoadViewBags()
        {
            var email = HttpContext.Session.GetString("AdminEmail");
            ViewBag.Departments = Enum.GetValues(typeof(Department)).Cast<Department>();
            ViewBag.ManegmentTypes = Enum.GetValues(typeof(ManegmentType)).Cast<ManegmentType>();
            ViewBag.Gender = new List<string> { "Female", "Male" };
            ViewBag.email = email;
        }
    }
}
