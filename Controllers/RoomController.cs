using MedicalPark.Dbcontext;
using MedicalPark.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MedicalPark.Controllers
{
    [Authorize(Roles = "Admin,Hospital Manager,Doctor,Nurse")]
    public class RoomController : Controller
    {
        private readonly HospitalDbContext _context;

        public RoomController(HospitalDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var rooms = await _context.Rooms.OrderBy(r => r.RoomName).ToListAsync();
            return View(rooms);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Hospital Manager")]
        public IActionResult Create()
        {
            return View(new Room { IsAvailable = true, IsSterile = true });
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Hospital Manager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Room room)
        {
            if (!ModelState.IsValid)
                return View(room);

            room.IsDeleted = false;
            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Hospital Manager")]
        public async Task<IActionResult> Edit(int id)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room == null)
                return NotFound();

            return View(room);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Hospital Manager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Room model)
        {
            if (id != model.Id || !ModelState.IsValid)
                return View(model);

            var room = await _context.Rooms.FindAsync(id);
            if (room == null)
                return NotFound();

            room.RoomName = model.RoomName;
            room.RoomType = model.RoomType;
            room.IsAvailable = model.IsAvailable;
            room.IsSterile = model.IsSterile;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Hospital Manager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room == null)
                return NotFound();

            room.IsDeleted = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
