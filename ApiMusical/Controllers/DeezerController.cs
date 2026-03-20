using ApiMusical.Models;
using ApiMusical.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiMusical.Controllers
{
    public class DeezerController : Controller
    {
        private readonly DeezerService _deezerService;

        public DeezerController(DeezerService deezerService)
        {
            _deezerService = deezerService;
        }

        public async Task<IActionResult> Index(string busqueda)
        {
            List<Cancion> canciones;

            if (!string.IsNullOrEmpty(busqueda))
            {
                 canciones = await _deezerService.GetCancion(busqueda);
            }
            else
            {
                canciones = await _deezerService.GetTopMexico(); 
            }

            return View(canciones); 
           }

        [HttpGet]
        public async Task<IActionResult> ObtenerArtista(string nombre)
        {
            if (string.IsNullOrEmpty(nombre))
                return RedirectToAction("Index");

            var listaArtista = await _deezerService.GetArtista(nombre);

            return View("Artista" ,listaArtista);
        }
    }
}
