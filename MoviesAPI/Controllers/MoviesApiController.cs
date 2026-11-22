using Microsoft.AspNetCore.Mvc;

namespace MoviesAPI.Controllers
{
    public class MoviesApiController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
