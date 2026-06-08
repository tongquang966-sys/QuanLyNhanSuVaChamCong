using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminAccountController : Controller
    {
        private readonly AppDbContext _context;

        public AdminAccountController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Logout()
        {
            ViewBag.SoDonChoDuyet = await _context.DonNghiPheps
                .CountAsync(x => x.TrangThai == "Chờ duyệt");

            HttpContext.Session.Clear();

            return RedirectToAction("Index", "Home", new { area = "" });
        }
    }
}