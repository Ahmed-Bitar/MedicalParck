using System.Net.Mail;
using MedicalPark.Dbcontext;
using MedicalPark.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static MedicalPark.Models.Doctor;

namespace MedicalPark.Controllers
{
    [Authorize(Roles = "Hospital Manager")]
    public class ManegmentDoctorController : Controller
    {
        private readonly EmailVerificationService _emailService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<AccountController> _logger;
        private readonly HospitalDbContext _context;
        private static readonly TimeSpan CodeValidityDuration = TimeSpan.FromMinutes(1.5);

        public ManegmentDoctorController(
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
        public IActionResult SendVerificationCodeForDoctor()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendVerificationCodeForDoctor(string email)
        {
            if (!IsValidEmail(email))
            {
                ModelState.AddModelError(nameof(email), "Please enter a valid email address.");
                return View();
            }

            email = email.Trim();
            var existingUser = await _userManager.FindByEmailAsync(email);
            if (existingUser != null)
            {
                ModelState.AddModelError(nameof(email), "An account with this email already exists.");
                return View();
            }

            var doctorCode = GenerateVerificationCode();
            var managerCode = GenerateVerificationCode();
            var codeGeneratedTime = DateTime.UtcNow;

            var doctorEmailSent = await _emailService.SendVerificationEmail(email, doctorCode);
            var managerEmailSent = await _emailService.SendVerificationEmail("ahmad.w.bitar@gmail.com", managerCode);

            if (!doctorEmailSent || !managerEmailSent)
            {
                ModelState.AddModelError(string.Empty, "Unable to send both verification emails. Please try again.");
                return View();
            }

            HttpContext.Session.SetString("DoctorEmail", email);
            HttpContext.Session.SetString("DoctorVerificationCode", doctorCode);
            HttpContext.Session.SetString("ManagerVerificationCodeDoctor", managerCode);
            HttpContext.Session.SetString("CodeGeneratedTimeDoctor", codeGeneratedTime.ToString("O"));

            return RedirectToAction(nameof(VerifyDoctorCodes));
        }

        [HttpGet]
        public IActionResult VerifyDoctorCodes()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult VerifyDoctorCodes(string doctorCode, string managerCode)
        {
            var savedDoctorCode = HttpContext.Session.GetString("DoctorVerificationCode");
            var savedManagerCode = HttpContext.Session.GetString("ManagerVerificationCodeDoctor");
            var generatedAtValue = HttpContext.Session.GetString("CodeGeneratedTimeDoctor");

            if (string.IsNullOrWhiteSpace(savedDoctorCode) ||
                string.IsNullOrWhiteSpace(savedManagerCode) ||
                !DateTime.TryParse(generatedAtValue, null, System.Globalization.DateTimeStyles.RoundtripKind, out var generatedAt))
            {
                return Json(new { success = false, message = "Verification code has expired or is invalid." });
            }

            if (DateTime.UtcNow - generatedAt > CodeValidityDuration)
            {
                return Json(new { success = false, message = "Verification code has expired." });
            }

            if (doctorCode != savedDoctorCode || managerCode != savedManagerCode)
            {
                return Json(new { success = false, message = "Invalid verification code(s)." });
            }

            HttpContext.Session.Remove("DoctorVerificationCode");
            HttpContext.Session.Remove("ManagerVerificationCodeDoctor");
            HttpContext.Session.Remove("CodeGeneratedTimeDoctor");

            return Json(new
            {
                success = true,
                message = "Verification successful.",
                redirectUrl = Url.Action(nameof(RegisterDoctor), "ManegmentDoctor")
            });
        }

        [HttpGet]
        public IActionResult RegisterDoctor()
        {
            ViewBag.Specialty = Enum.GetValues(typeof(DoctorSpecialty)).Cast<DoctorSpecialty>().ToList();
            ViewBag.email = HttpContext.Session.GetString("DoctorEmail");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RegisterDoctor(DoctorRegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new Doctor
                {
                    Name = model.Name,
                    UserName = model.Name.Replace(" ", ""),
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    Gender = model.Gender,
                    Specialty = model.Specialty,
                    Salery = model.Salery,
                    UserType = "Doctor",
                    JoindedTime = DateTimeOffset.UtcNow,
                    ConditionJoind = "New Doctor",
                };

                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    string roleName = "Doctor";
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

            HttpContext.Session.SetString("DoctorEmail", model.Email ?? string.Empty);
            ViewBag.Specialty = Enum.GetValues(typeof(DoctorSpecialty)).Cast<DoctorSpecialty>().ToList();
            ViewBag.email = model.Email;
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.Id == id);
            if (doctor == null)
            {
                return NotFound("Doctor not found.");
            }

            return View(doctor);
        }

        [HttpGet]
        public async Task<IActionResult> EditDoctor(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null)
            {
                return NotFound();
            }

            var vm = new DoctorEditViewModel
            {
                Id = doctor.Id,
                Name = doctor.Name,
                Email = doctor.Email ?? string.Empty,
                PhoneNumber = doctor.PhoneNumber ?? string.Empty,
                Gender = doctor.Gender,
                Specialty = doctor.Specialty,
                Salery = doctor.Salery
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDoctor(int id, DoctorEditViewModel model)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            doctor.Name = model.Name;
            doctor.Gender = model.Gender;
            doctor.Specialty = model.Specialty;
            doctor.Email = model.Email;
            doctor.Salery = model.Salery;
            doctor.PhoneNumber = model.PhoneNumber;
            doctor.UserType = "Doctor";

            _context.Update(doctor);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "UserManegment");
        }

        [HttpPost]
        public async Task<IActionResult> ExecuteUpdateAsync()
        {
            await _context.Doctors
                .Where(b => b.JoindedTime < DateTimeOffset.UtcNow)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(b => b.ConditionJoind, "Oldest"));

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
