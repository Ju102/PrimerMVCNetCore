using Microsoft.AspNetCore.Mvc;
using PrimerMVCNetCore.Models;

namespace PrimerMVCNetCore.Controllers
{
    public class InformacionController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ControladorVista()
        {
            // Vamos a enviar información simple a nuestra vista
            ViewData["NOMBRE"] = "Julio";
            ViewData["EDAD"] = 23;
            ViewBag.Ciudad = "Madrid";
            return View();
        }

        public IActionResult ControladorVistaModel()
        {
            Persona persona = new Persona();
            persona.Nombre = "Julio";
            persona.Email = "julio@email.com";
            persona.Edad = 23;

            return View();
        }

        public IActionResult VistaControladorGet(string saludo, /*System.Nullable<int> year*/ int? year)
        {
            if (saludo != null && year != null)
            {
                ViewData["MENSAJE"] = saludo + ". Estamos en el año " + year;
                return View();
            } else
            {
                ViewBag.MENSAJE = "No se han recibido todos los parámetros necesarios";
                return View();
            }
        }

        public IActionResult VistaControllerPost()
        {
            return View();
        }

        [HttpPost]
        public IActionResult VistaControllerPost(Persona persona, string aficion)
        {
            ViewData["MENSAJE"] = persona.Nombre + ", con email: " + persona.Email + ", y " + persona.Edad + " años," +
                " tiene como aficion: " + aficion;
            return View();
        }
    }
}