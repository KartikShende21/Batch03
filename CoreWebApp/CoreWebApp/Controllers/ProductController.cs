using Microsoft.AspNetCore.Mvc;

namespace CoreWebApp.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Create()
        {
            return View();
        }
    }
}
