using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Models;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CaLamViecController : Controller
    {
        private readonly AppDbContext _context;

        public CaLamViecController(AppDbContext context)
        {
            _context = context;
        }

        // ================== LIST ==================
        public async Task<IActionResult> Index()
        {
            ViewBag.SoDonChoDuyet = await _context.DonNghiPheps
                .CountAsync(x => x.TrangThai == "Chờ duyệt");

            var data = await _context.CaLamViecs
                .OrderBy(x => x.TenCa)
                .ToListAsync();

            return View(data);
        }

        // ================== CREATE ==================
        public async Task<IActionResult> Create()
        {
            ViewBag.SoDonChoDuyet = await _context.DonNghiPheps
                .CountAsync(x => x.TrangThai == "Chờ duyệt");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CaLamViec model)
        {
            ViewBag.SoDonChoDuyet = await _context.DonNghiPheps
                .CountAsync(x => x.TrangThai == "Chờ duyệt");

            if (!ModelState.IsValid)
                return View(model);

            if (model.ChoPhepTrePhut < 0)
                model.ChoPhepTrePhut = 0;

            if (model.ChoPhepSomPhut < 0)
                model.ChoPhepSomPhut = 0;

            model.IsActive = true;

            _context.CaLamViecs.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ================== EDIT ==================
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.SoDonChoDuyet = await _context.DonNghiPheps
                .CountAsync(x => x.TrangThai == "Chờ duyệt");

            var ca = await _context.CaLamViecs.FindAsync(id);
            if (ca == null) return NotFound();

            return View(ca);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CaLamViec model)
        {
            ViewBag.SoDonChoDuyet = await _context.DonNghiPheps
                .CountAsync(x => x.TrangThai == "Chờ duyệt");

            if (id != model.Id) return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            _context.Update(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ================== DELETE ==================
        public async Task<IActionResult> Delete(int id)
        {
            ViewBag.SoDonChoDuyet = await _context.DonNghiPheps
                .CountAsync(x => x.TrangThai == "Chờ duyệt");

            var ca = await _context.CaLamViecs.FindAsync(id);
            if (ca == null) return NotFound();

            return View(ca);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            ViewBag.SoDonChoDuyet = await _context.DonNghiPheps
                .CountAsync(x => x.TrangThai == "Chờ duyệt");

            var ca = await _context.CaLamViecs.FindAsync(id);
            if (ca != null)
            {
                ca.IsActive = false;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}