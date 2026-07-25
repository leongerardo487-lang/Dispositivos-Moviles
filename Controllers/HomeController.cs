using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoginMvcMariaDb.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.MensajeLogin = TempData["MensajeLogin"] as string;
            ViewBag.DogImageUrl = TempData["DogImageUrl"] as string;

            return View();
        }
    }
}
