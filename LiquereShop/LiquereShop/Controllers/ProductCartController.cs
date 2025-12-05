using LiquereShop.Data;
using Microsoft.AspNetCore.Mvc;

namespace LiquereShop.Controllers
{
    public class ProductCartController : Controller
    {
        public IActionResult Products()
        {
            return View();
        }

    }

}
