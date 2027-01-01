using System.Net.Mail;
using MedicalPark.Dbcontext;
using MedicalPark.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MedicalPark.Controllers
{
    [Authorize(Roles = "Hospital Manager")]
    public class ManegmentNurseController : Controller
    {
        private readonly EmailVerificationService _emailService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<AccountController> _logger;
        private readonly HospitalDbContext _context;
        private static readonly TimeSpan CodeValidityDuration = TimeSpan.FromMinutes(1.5);

        public ManegmentNurseController(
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
        public IActionResult SendVerificationCodeNurse()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SendVerificationCodeNurse(string email)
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

            var nurseCode = GenerateVerificationCode();
            var managerCode = GenerateVerificationCode();
            var codeGeneratedTime = DateTime.UtcNow;

            bool nurseEmailSent = await _emailService.SendVerificationEmail(email, nurseCode);
            bool managerEmailSent = await _emailService.SendVerificationEmail("ahmad.w.bitar@gmail.com", managerCode);

            if (nurseEmailSent && managerEmailSent)
            {
                HttpContext.Session.SetString("NurseEmail", email);
                HttpContext.Session.SetString("NurseVerificationCode", nurseCode);
                HttpContext.Session.SetString("ManagerVerificationCodeNurse", managerCode);
                HttpContext.Session.SetString("CodeGeneratedTimeNurse", codeGeneratedTime.ToString("O"));

                return Json(new
                {
                    success = true,
                    message = "Verification codes sent successfully.",
                    redirectUrl = Url.Action("VerifyNurseCodes", "ManegmentNurse")
                });
            }

            return Json(new { success = false, message = "Failed to send verification code." });
        }

        [HttpGet]
        public IActionResult VerifyNurseCodes()
        {
            return View();
        }

        [HttpPost]
        public IActionResult VerifyNurseCodes(string nurseCode, string managerCode)
        {
            var savedNurseCode = HttpContext.Session.GetString("NurseVerificationCode");
            var savedManagerCode = HttpContext.Session.GetString("ManagerVerificationCodeNurse");
            var generatedAtValue = HttpContext.Session.GetString("CodeGeneratedTimeNurse");

            if (string.IsNullOrWhiteSpace(savedNurseCode) ||
                string.IsNullOrWhiteSpace(savedManagerCode) ||
                !DateTime.TryParse(generatedAtValue, null, System.Globalization.DateTimeStyles.RoundtripKind, out var codeGeneratedTime))
            {
                return Json(new { success = false, message = "Verification code has expired or is invalid." });
            }

            if (DateTime.UtcNow - codeGeneratedTime > CodeValidityDuration)
            {
                return Json(new { success = false, message = "Verification code has expired." });
            }

            if (nurseCode == savedNurseCode && managerCode == savedManagerCode)
            {
                HttpContext.Session.Remove("NurseVerificationCode");
                HttpContext.Session.Remove("ManagerVerificationCodeNurse");
                HttpContext.Session.Remove("CodeGeneratedTimeNurse");

                return Json(new
                {
                    success = true,
                    message = "Verification successful.",
                    redirectUrl = Url.Action(nameof(RegisterNurse), "ManegmentNurse")
                });
            }

            return Json(new { success = false, message = "Invalid verification code(s)." });
        }

        [HttpGet]
        public IActionResult RegisterNurse()
        {
            var email = HttpContext.Session.GetString("NurseEmail");
            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction(nameof(SendVerificationCodeNurse));
            }

            ViewBag.email = email;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RegisterNurse(NurseRegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new Nurse
                {
                    Name = model.Name,
                    UserName = model.Name.Replace(" ", ""),
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    UserType = "Nurse",
                    Gender = model.Gender,
                    Salary = model.Salery,
                };

                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    string roleName = "Nurse";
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

            HttpContext.Session.SetString("NurseEmail", model.Email ?? string.Empty);
            ViewBag.email = model.Email;
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var nurse = await _context.Nurses.FirstOrDefaultAsync(n => n.Id == id);
            if (nurse == null)
            {
                return NotFound("Nurse not found.");
            }

            return View(nurse);
        }

        [HttpGet]
        public async Task<IActionResult> EditNurse(int id)
        {
            var nurse = await _context.Nurses.FindAsync(id);
            if (nurse == null)
            {
                return NotFound();
            }

            var vm = new NurseEditViewModel
            {
                Id = nurse.Id,
                Name = nurse.Name,
                Email = nurse.Email ?? string.Empty,
                PhoneNumber = nurse.PhoneNumber ?? string.Empty,
                Gender = nurse.Gender,
                Salary = nurse.Salary
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditNurse(int id, NurseEditViewModel model)
        {
            var nurse = await _context.Nurses.FindAsync(id);
            if (nurse == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            nurse.Name = model.Name;
            nurse.Gender = model.Gender;
            nurse.Email = model.Email;
            nurse.PhoneNumber = model.PhoneNumber;
            nurse.Salary = model.Salary;
            nurse.UserType = "Nurse";

            _context.Update(nurse);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "UserManegment");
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
    }
}
