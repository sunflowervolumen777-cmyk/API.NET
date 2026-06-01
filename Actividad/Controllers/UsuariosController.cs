using Actividad.Repositories;
using System.Web.Mvc;

namespace Actividad.Controllers
{
    public class UsuariosController : Controller
    {
        private ActionResult VerificarAdmin()
        {
            if (Session["UsuarioId"] == null)
                return RedirectToAction("Login", "Auth");
            if (Session["UsuarioRol"]?.ToString() != "Administrador")
            {
                TempData["Error"] = "Acceso denegado: se requiere rol Administrador.";
                return RedirectToAction("Crear", "Solicitud");
            }
            return null;
        }

        [HttpGet]
        public ActionResult Index()
        {
            var r = VerificarAdmin(); if (r != null) return r;
            var usuarios = UsuarioRepository.ObtenerTodos();
            return View(usuarios);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult CambiarEstado(int id, bool activo)
        {
            var r = VerificarAdmin(); if (r != null) return r;

            if ((int)Session["UsuarioId"] == id)
            {
                TempData["Error"] = "No puede desactivar su propia cuenta.";
                return RedirectToAction("Index");
            }

            UsuarioRepository.CambiarEstado(id, activo);
            TempData["Exito"] = activo ? "Usuario activado." : "Usuario desactivado.";
            return RedirectToAction("Index");
        }
    }
}
