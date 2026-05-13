using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Areas.Identity
{
    [Area("Identity")]
    public class ProfielController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
