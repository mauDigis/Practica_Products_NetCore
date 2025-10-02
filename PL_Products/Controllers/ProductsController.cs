using Microsoft.AspNetCore.Mvc;

namespace PL_Products.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult GetAll()
        {
            return View();
        }
    }
}
