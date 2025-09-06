using Microsoft.AspNetCore.Mvc;

namespace ProductsAPI.Controllers
{
    public class ApiProductsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
