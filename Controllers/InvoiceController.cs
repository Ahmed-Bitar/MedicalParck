using MedicalPark.Dbcontext;
using MedicalPark.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MedicalPark.Controllers
{
    [Authorize(Roles = "Admin,Hospital Manager,Doctor")]
    public class InvoiceController : Controller
    {
        private readonly HospitalDbContext _context;

        public InvoiceController(HospitalDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var invoices = await _context.Invoices
                .Include(i => i.Patient)
                .Include(i => i.Doctor)
                .OrderByDescending(i => i.Date)
                .ToListAsync();

            return View(invoices);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Hospital Manager")]
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            return View(new Invoice { Date = DateTime.Now });
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Hospital Manager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Invoice invoice)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return View(invoice);
            }

            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Hospital Manager")]
        public async Task<IActionResult> Edit(int id)
        {
            var invoice = await _context.Invoices.FindAsync(id);
            if (invoice == null)
                return NotFound();

            await LoadDropdowns();
            return View(invoice);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Hospital Manager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Invoice model)
        {
            if (id != model.Id || !ModelState.IsValid)
            {
                await LoadDropdowns();
                return View(model);
            }

            var invoice = await _context.Invoices.FindAsync(id);
            if (invoice == null)
                return NotFound();

            invoice.PatientId = model.PatientId;
            invoice.DoctorId = model.DoctorId;
            invoice.Date = model.Date;
            invoice.TotalAmount = model.TotalAmount;
            invoice.Notes = model.Notes;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var invoice = await _context.Invoices
                .Include(i => i.Patient)
                .Include(i => i.Doctor)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (invoice == null)
                return NotFound();

            return View(invoice);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Hospital Manager")]
        public async Task<IActionResult> Delete(int id)
        {
            var invoice = await _context.Invoices
                .Include(i => i.Patient)
                .Include(i => i.Doctor)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (invoice == null)
                return NotFound();

            return View(invoice);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin,Hospital Manager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var invoice = await _context.Invoices.FindAsync(id);
            if (invoice == null)
                return NotFound();

            _context.Invoices.Remove(invoice);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDropdowns()
        {
            ViewBag.Patients = new SelectList(await _context.Patients.Where(p => !p.IsDeleted).ToListAsync(), "Id", "Name");
            ViewBag.Doctors = new SelectList(await _context.Doctors.Where(d => !d.IsDeleted).ToListAsync(), "Id", "Name");
        }
    }
}
