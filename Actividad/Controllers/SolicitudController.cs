using System.Web.Mvc;

namespace Actividad.Controllers
{
    public class SolicitudController : Controller
    {
        public ActionResult Crear()
        {
            if (Session["UsuarioId"] == null)
                return RedirectToAction("Login", "Auth");

            ViewBag.UsuarioNombre = Session["UsuarioNombre"]?.ToString();
            ViewBag.UsuarioCorreo = Session["UsuarioCorreo"]?.ToString();

            return View();
        }
    }
}
