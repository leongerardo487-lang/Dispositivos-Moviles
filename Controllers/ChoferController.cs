/* Autor: Edgardo Cardona
   Empresa: Unimex
   Fecha: 15-07-26
   Marca Cambio: Edgardo Cardona 15-07-26
                 Javier Garcia 15-07-26
                 Owen Rios 15-07-26
                 Gerardo Leon 15-07-26
                 Oscar Jimenez 15-07-26*/

using LoginMvcMariaDb.Services;
using LoginMvcMariaDb.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LoginMvcMariaDb.Controllers
{
    public class ChoferController : Controller
    {
        private readonly IChoferService _choferService;
        public ChoferController(IChoferService choferService) => _choferService = choferService;

        [HttpGet]
        public IActionResult Registro() => View(new RegistroChoferViewModel());

        [HttpPost]
        public async Task<IActionResult> Registro(RegistroChoferViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var resultado = await _choferService.RegistrarAsync(model);
            ViewBag.Mensaje = resultado.Mensaje;
            return View(model);
        }

        [HttpGet]
        public IActionResult Gps(int idChofer) // pantalla con el mapa Leaflet, ver 6.x MAUI para el mismo patrón
        {
            ViewBag.IdChofer = idChofer;
            return View();
        }
    }
}