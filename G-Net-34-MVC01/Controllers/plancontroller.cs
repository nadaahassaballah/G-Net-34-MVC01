using G_Net_34_MVC01.DBContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace G_Net_34_MVC01.Controllers
{
    public class plancontroller(GYMDBCONTEXT context) : Controller
    {
        public async Task <IActionResult> Index()
        {
            var plans = await context.plans.ToListAsync();
            return  View(plans);
        }
        public async Task<IActionResult>Details(int id)
        {
            var plans = await context.plans.FirstAsync(x=>x.Id==id);
            if (plans== null)
            return RedirectToAction(nameof(Index));
            return View(plans);
        }
    }
}
