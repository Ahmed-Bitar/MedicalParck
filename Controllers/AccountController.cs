using MedicalPark.Dbcontext;
using MedicalPark.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;

namespace MedicalPark.Controllers
{
    public class AccountController : Controller
    {
        private readonly EmailVerificationService _emailService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<AccountController> _logger;
        private readonly HospitalDbContext _context;
        private static readonly TimeSpan CodeValidityDuration = TimeSpan.FromMinutes(1.5);

        public AccountController(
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

        public IActionResult IndexLoginSigin()
        {
            return View();
        }

        public IActionResult PatientManegment()
        {
            return View();
        }

        [HttpGet]
        public IActionResult SendVerificationCode()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SendVerificationCode(string email)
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

            var verificationCode = GenerateVerificationCode();
            var codeGeneratedTime = DateTime.UtcNow;

            bool emailSent = await _emailService.SendVerificationEmail(email, verificationCode);

            if (emailSent)
            {
                HttpContext.Session.SetString("PatientEmail", email);
                HttpContext.Session.SetString("PatientVerificationCode", verificationCode);
                HttpContext.Session.SetString("PatientCodeGeneratedTime", codeGeneratedTime.ToString("O"));

                _logger.LogInformation("Verification code sent to {Email}.", email);
                return Json(new
                {
                    success = true,
                    message = "Verification code sent successfully.",
                    redirectUrl = Url.Action("VerifyCode", "Account")
                });
            }

            _logger.LogError("Failed to send verification code to {Email}.", email);
            return Json(new { success = false, message = "Failed to send verification code. Please try again." });
        }

        [HttpGet]
        public IActionResult VerifyCode()
        {
            return View();
        }

        [HttpPost]
        public IActionResult VerifyCode(string code)
        {
            var savedCode = HttpContext.Session.GetString("PatientVerificationCode");
            var generatedAtValue = HttpContext.Session.GetString("PatientCodeGeneratedTime");

            if (string.IsNullOrEmpty(savedCode) ||
                !DateTime.TryParse(generatedAtValue, null, System.Globalization.DateTimeStyles.RoundtripKind, out var codeGeneratedTime))
            {
                return Json(new { success = false, message = "Verification code has expired or is invalid." });
            }

            if (DateTime.UtcNow - codeGeneratedTime > CodeValidityDuration)
            {
                return Json(new { success = false, message = "Verification code has expired." });
            }

            if (code == savedCode)
            {
                HttpContext.Session.Remove("PatientVerificationCode");
                HttpContext.Session.Remove("PatientCodeGeneratedTime");

                return Json(new
                {
                    success = true,
                    message = "Verification has been completed successfully.",
                    redirectUrl = Url.Action("RegisterPationt", "Account")
                });
            }

            return Json(new { success = false, message = "Invalid verification code." });
        }

        private string GenerateVerificationCode()
        {
            return Random.Shared.Next(100000, 999999).ToString();
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new MailAddress(email.Trim());
                return addr.Address == email.Trim();
            }
            catch
            {
                return false;
            }
        }

        [HttpGet]
        public IActionResult RegisterPationt()
        {
            var email = HttpContext.Session.GetString("PatientEmail");
            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction(nameof(SendVerificationCode));
            }

            ViewBag.email = email;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RegisterPationt(patientRegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                string roleName = "Patient";

                var user = new Patient
                {
                    Name = model.Name,
                    UserName = model.Name.Replace(" ", ""),
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    Gender = model.Gender,
                    UserType = "Patient",
                    Adres = model.Adres,
                    Age = model.Age,
                    MedicalCondition = "Normal condition",
                    DiseaseName = "None"
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    if (!await _roleManager.RoleExistsAsync(roleName))
                    {
                        await _roleManager.CreateAsync(new ApplicationRole(roleName));
                    }

                    await _userManager.AddToRoleAsync(user, roleName);
                    await _signInManager.SignInAsync(user, isPersistent: false);

                    HttpContext.Session.Remove("PatientEmail");
                    return RedirectToAction("Index", "Home");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            HttpContext.Session.SetString("PatientEmail", model.Email ?? string.Empty);
            ViewBag.email = model.Email;
            return View(model);
        }

        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            return View(user);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> ProfileUpdate()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var vm = new ProfileUpdateViewModel
            {
                UserName = user.UserName ?? string.Empty,
                Name = user.Name,
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber ?? string.Empty,
                Gender = user.Gender
            };

            return View(vm);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProfileUpdate(ProfileUpdateViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (!ModelState.IsValid)
            {
                model.UserName = user.UserName ?? string.Empty;
                return View(model);
            }

            user.Name = model.Name;
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;
            user.Gender = model.Gender;

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                TempData["Success"] = "Profile updated successfully.";
                return RedirectToAction(nameof(Profile));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            model.UserName = user.UserName ?? string.Empty;
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(IndexLoginSigin));
        }
    }
}
