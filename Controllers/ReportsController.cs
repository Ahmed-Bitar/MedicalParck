using MedicalPark.Dbcontext;
using MedicalPark.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MedicalPark.Controllers
{
    [Authorize(Roles = "Admin,Patient,Nurse,Doctor,Hospital Manager")]
    public class ReportsController : Controller
    {
        private readonly HospitalDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReportsController(
            HospitalDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [Authorize(Roles = "Patient,Nurse,Doctor,Admin")]
        [HttpGet]
        public async Task<IActionResult> UserIndex()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            var reports = await _context.Reports
                .Where(r => r.UserId == currentUser.Id)
                .ToListAsync();
            return View(reports);
        }

        [Authorize(Roles = "Hospital Manager")]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var reports = await _context.Reports.ToListAsync();
            return View(reports);
        }

        [Authorize(Roles = "Admin,Patient,Nurse,Doctor")]
        [HttpGet]
        public IActionResult Create()
        {
            LoadReportViewBags();
            return View(new Report());
        }

        [Authorize(Roles = "Admin,Patient,Nurse,Doctor")]
        [HttpPost]
        public async Task<IActionResult> Create(Report report, ReportDto reportDto)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            report.Description = reportDto.Description ?? report.Description;
            report.UserId = currentUser.Id;
            report.UserName = currentUser.Name;
            report.CreatedDate = DateTime.Now;

            _context.Reports.Add(report);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(UserIndex));
        }

        [Authorize(Roles = "Admin,Patient,Nurse,Doctor,Hospital Manager")]
        public async Task<IActionResult> Details(int id)
        {
            var report = await _context.Reports.FirstOrDefaultAsync(r => r.Id == id);
            if (report == null)
            {
                return NotFound();
            }

            return View(report);
        }

        [Authorize(Roles = "Admin,Patient,Nurse,Doctor")]
        public async Task<IActionResult> Edit(int id)
        {
            var report = await _context.Reports.FindAsync(id);
            if (report == null)
            {
                return NotFound();
            }

            return View(report);
        }

        [Authorize(Roles = "Admin,Patient,Nurse,Doctor")]
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Report report)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Unauthorized();
            }

            if (id != report.Id)
            {
                return NotFound();
            }

            var existing = await _context.Reports.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.Description = report.Description;
            existing.ReportTypes = report.ReportTypes;
            existing.PatientReport = report.PatientReport;
            existing.StaffReport = report.StaffReport;
            existing.ManagementReport = report.ManagementReport;
            existing.EmergencyReport = report.EmergencyReport;
            existing.VisitorReport = report.VisitorReport;
            existing.UserName = currentUser.Name;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(UserIndex));
        }

        [Authorize(Roles = "Admin,Patient,Nurse,Doctor")]
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var report = await _context.Reports.FirstOrDefaultAsync(r => r.Id == id);
            if (report == null)
            {
                return NotFound();
            }

            return View("DeleteConfirmed", report);
        }

        [Authorize(Roles = "Admin,Patient,Nurse,Doctor")]
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var report = await _context.Reports.FindAsync(id);
            if (report == null)
            {
                return NotFound();
            }

            _context.Reports.Remove(report);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(UserIndex));
        }

        private void LoadReportViewBags()
        {
            ViewBag.ReportTypes = Enum.GetValues(typeof(Report.ReportType)).Cast<Report.ReportType>().ToList();
            ViewBag.PatientReports = Enum.GetValues(typeof(Report.PatientReportType)).Cast<Report.PatientReportType>().ToList();
            ViewBag.StaffReports = Enum.GetValues(typeof(Report.StaffReportType)).Cast<Report.StaffReportType>().ToList();
            ViewBag.ManagementReports = Enum.GetValues(typeof(Report.ManagementReportType)).Cast<Report.ManagementReportType>().ToList();
            ViewBag.EmergencyReports = Enum.GetValues(typeof(Report.EmergencyReportType)).Cast<Report.EmergencyReportType>().ToList();
            ViewBag.VisitorReports = Enum.GetValues(typeof(Report.VisitorReportType)).Cast<Report.VisitorReportType>().ToList();
        }
    }
}
