using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_project.Entities;

namespace MVC_project.Controllers
{
    public class PlanController : Controller
    {
        private readonly AppDBContext _context = new AppDBContext();

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var plans = await _context.Plans.ToListAsync();

            return View(plans);
        }
    }
}
