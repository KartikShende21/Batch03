using Microsoft.AspNetCore.Mvc;

namespace AreaExmaple.Areas.Admin.Controllers
{
    public class LoginController : Controller
    {
        [Area("Admin")]
        public IActionResult Register()
        {
            return View();
        }
    }
}
