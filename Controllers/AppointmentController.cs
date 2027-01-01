using MedicalPark.Dbcontext;
using MedicalPark.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MedicalPark.Controllers
{
    [Authorize(Roles = "Admin,Doctor,Patient,Nurse")]
    public class AppointmentController : Controller
    {
        private readonly HospitalDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AppointmentController(
            HospitalDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> PatientIndex()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser is not Patient patientUser)
            {
                return Unauthorized("Only patients can access this page.");
            }

            var appointments = await _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .Where(a => a.PatientId == patientUser.Id)
                .ToListAsync();

            return View(appointments);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Doctor,Nurse")]
        public async Task<IActionResult> Index()
        {
            var appointments = await _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .ToListAsync();

            return View(appointments);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            await LoadDoctorAndPatientData();
            return View(new Appointment { Rendezvous = DateTime.Now.AddDays(1) });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(AppointmentDto appointmentDto)
        {
            var doctor = await _context.Doctors.FindAsync(appointmentDto.DoctorId);
            var patient = await _context.Patients.FindAsync(appointmentDto.PatientId);

            if (doctor == null || patient == null)
            {
                ModelState.AddModelError(string.Empty, "Please select a valid doctor and patient.");
                await LoadDoctorAndPatientData();
                return View(new Appointment());
            }

            var appointment = new Appointment
            {
                DoctorId = doctor.Id,
                DoctorName = doctor.Name,
                PatientId = patient.Id,
                PatientName = patient.Name,
                CreatedDate = DateTime.Now,
                ClosedDate = null,
                Rendezvous = appointmentDto.Rendezvous,
                Sickness = appointmentDto.Sickness ?? string.Empty
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> CreatePatient()
        {
            await LoadDoctorAndPatientData();
            return View(new Appointment { Rendezvous = DateTime.Now.AddDays(1) });
        }

        [HttpPost]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> CreatePatient(AppointmentDto appointmentDto)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser is not Patient patientUser)
            {
                return Unauthorized("Only patients can create appointments.");
            }

            var doctor = await _context.Doctors.FindAsync(appointmentDto.DoctorId);
            if (doctor == null)
            {
                ModelState.AddModelError(string.Empty, "Please select a valid doctor.");
                await LoadDoctorAndPatientData();
                return View(new Appointment());
            }

            var appointment = new Appointment
            {
                DoctorId = doctor.Id,
                DoctorName = doctor.Name,
                PatientId = patientUser.Id,
                PatientName = patientUser.Name,
                CreatedDate = DateTime.Now,
                ClosedDate = null,
                Rendezvous = appointmentDto.Rendezvous,
                Sickness = appointmentDto.Sickness ?? string.Empty
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(PatientIndex));
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Patient")]
        public async Task<IActionResult> Edit(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
            {
                return NotFound("Appointment not found.");
            }

            await LoadDoctorAndPatientData();
            return View(appointment);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Patient")]
        public async Task<IActionResult> Edit(int id, AppointmentDto appointmentDto)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
            {
                return NotFound("Appointment not found.");
            }

            appointment.Rendezvous = appointmentDto.Rendezvous;
            appointment.Sickness = appointmentDto.Sickness ?? string.Empty;

            await _context.SaveChangesAsync();

            if (User.IsInRole("Patient") && !User.IsInRole("Admin"))
            {
                return RedirectToAction(nameof(PatientIndex));
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Doctor,Patient,Nurse")]
        public async Task<IActionResult> Details(int id)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
            {
                return NotFound("Appointment not found.");
            }

            return View(appointment);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Patient")]
        public async Task<IActionResult> Delete(int id)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
            {
                return NotFound("Appointment not found.");
            }

            return View("DeleteConfirmed", appointment);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
            {
                return NotFound("Appointment not found.");
            }

            _context.Appointments.Remove(appointment);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Patient")]
        public async Task<IActionResult> PatientDelete(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
            {
                return NotFound("Appointment not found.");
            }

            _context.Appointments.Remove(appointment);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(PatientIndex));
        }

        private async Task LoadDoctorAndPatientData()
        {
            ViewBag.Doctors = new SelectList(await _context.Doctors.Where(e => !e.IsDeleted).ToListAsync(), "Id", "Name");
            ViewBag.Patients = new SelectList(await _context.Patients.Where(e => !e.IsDeleted).ToListAsync(), "Id", "Name");
        }
    }
}
