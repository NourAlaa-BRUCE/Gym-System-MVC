using Microsoft.EntityFrameworkCore;
using C48GYM_System_FrontRepo.Data;
using Microsoft.AspNetCore.Mvc;

namespace C48GYM_System_FrontRepo.Controllers
{
    public class PlanController : Controller
    {
        private readonly GymDbContext _context;

        public PlanController(GymDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var plans = _context.Plans
                .AsNoTracking()
                .ToList();

            return View(plans);
        }
    }
}
