using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SystemController : Controller
    {
        private readonly AppDbContext _context;

        public SystemController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Config()
        {
            var list = await _context.SystemConfigs.ToListAsync();
            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> Update(int id, string value)
        {
            var config = await _context.SystemConfigs.FindAsync(id);

            if (config != null)
            {
                config.ConfigValue = value;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Config");
        }
    }
}