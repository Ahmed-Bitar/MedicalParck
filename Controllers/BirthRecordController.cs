using MedicalPark.Dbcontext;
using MedicalPark.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MedicalPark.Controllers
{
    [Authorize(Roles = "Admin,Doctor,Nurse")]
    public class BirthRecordController : Controller
    {
        private readonly HospitalDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BirthRecordController(HospitalDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var births = await _context.BirthRecords
                .Include(b => b.Patient)
                .Include(b => b.Doctor)
                .Include(b => b.Nurse)
                .Include(b => b.Room)
                .Where(b => !b.IsDeleted)
                .ToListAsync();

            return View(births);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            return View(new BirthRecord { OperationStartTime = DateTime.Now, Status = Status.Finished });
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Doctor")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BirthRecord birthRecord)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return View(birthRecord);
            }

            var currentUser = await _userManager.GetUserAsync(User);
            var patient = await _context.Patients.FindAsync(birthRecord.PatientId);
            var doctor = await _context.Doctors.FindAsync(birthRecord.DoctorId);
            var nurse = await _context.Nurses.FindAsync(birthRecord.NurseId);
            var room = await _context.Rooms.FindAsync(birthRecord.RoomId);

            if (patient == null || doctor == null || nurse == null || room == null)
            {
                ModelState.AddModelError(string.Empty, "Please select valid mother/patient, doctor, nurse, and room.");
                await LoadDropdowns();
                return View(birthRecord);
            }

            birthRecord.CreatedByAdminName = currentUser?.Name;
            birthRecord.PatientName = patient.Name;
            birthRecord.DoctorName = doctor.Name;
            birthRecord.NurseName = nurse.Name;
            birthRecord.RoomName = room.RoomName;

            _context.BirthRecords.Add(birthRecord);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> Edit(int id)
        {
            var birthRecord = await _context.BirthRecords.FindAsync(id);
            if (birthRecord == null || birthRecord.IsDeleted)
                return NotFound();

            await LoadDropdowns();
            return View(birthRecord);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Doctor")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BirthRecord model)
        {
            if (id != model.Id || !ModelState.IsValid)
            {
                await LoadDropdowns();
                return View(model);
            }

            var birthRecord = await _context.BirthRecords.FindAsync(id);
            if (birthRecord == null || birthRecord.IsDeleted)
                return NotFound();

            birthRecord.Name = model.Name;
            birthRecord.FatherName = model.FatherName;
            birthRecord.BirthWeight = model.BirthWeight;
            birthRecord.BirthLength = model.BirthLength;
            birthRecord.NewbornCondition = model.NewbornCondition;
            birthRecord.OperationStartTime = model.OperationStartTime;
            birthRecord.DurationInMinutes = model.DurationInMinutes;
            birthRecord.CostOfOperation = model.CostOfOperation;
            birthRecord.Description = model.Description;
            birthRecord.Status = model.Status;
            birthRecord.PatientId = model.PatientId;
            birthRecord.DoctorId = model.DoctorId;
            birthRecord.NurseId = model.NurseId;
            birthRecord.RoomId = model.RoomId;

            birthRecord.PatientName = (await _context.Patients.FindAsync(model.PatientId))?.Name;
            birthRecord.DoctorName = (await _context.Doctors.FindAsync(model.DoctorId))?.Name;
            birthRecord.NurseName = (await _context.Nurses.FindAsync(model.NurseId))?.Name;
            birthRecord.RoomName = (await _context.Rooms.FindAsync(model.RoomId))?.RoomName;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var birthRecord = await _context.BirthRecords
                .Include(b => b.Patient)
                .Include(b => b.Doctor)
                .Include(b => b.Nurse)
                .Include(b => b.Room)
                .FirstOrDefaultAsync(b => b.Id == id && !b.IsDeleted);

            if (birthRecord == null)
                return NotFound();

            return View(birthRecord);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var birthRecord = await _context.BirthRecords
                .Include(b => b.Patient)
                .Include(b => b.Doctor)
                .FirstOrDefaultAsync(b => b.Id == id && !b.IsDeleted);

            if (birthRecord == null)
                return NotFound();

            return View(birthRecord);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var birthRecord = await _context.BirthRecords.FindAsync(id);
            if (birthRecord == null)
                return NotFound();

            birthRecord.IsDeleted = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDropdowns()
        {
            ViewBag.Patients = new SelectList(await _context.Patients.Where(p => !p.IsDeleted).ToListAsync(), "Id", "Name");
            ViewBag.Doctors = new SelectList(await _context.Doctors.Where(d => !d.IsDeleted).ToListAsync(), "Id", "Name");
            ViewBag.Nurses = new SelectList(await _context.Nurses.Where(n => !n.IsDeleted).ToListAsync(), "Id", "Name");
            ViewBag.Rooms = new SelectList(await _context.Rooms.Where(r => !r.IsDeleted && r.IsAvailable).ToListAsync(), "Id", "RoomName");
        }
    }
}
