using Actividad.Models;
using Actividad.Repositories;
using System.Web.Mvc;

namespace Actividad.Controllers
{
    public class PerfilController : Controller
    {
        private int? IdSesion => Session["UsuarioId"] != null ? (int?)Session["UsuarioId"] : null;

        private ActionResult Guard()
        {
            if (IdSesion == null) return RedirectToAction("Login", "Auth");
            return null;
        }

        [HttpGet]
        public ActionResult Index()
        {
            var r = Guard(); if (r != null) return r;
            var u = UsuarioRepository.ObtenerPorId(IdSesion.Value);
            if (u == null) return RedirectToAction("Logout", "Auth");

            var vm = new PerfilViewModel
            {
                Id             = u.Id,
                NombreCompleto = u.NombreCompleto,
                NombreUsuario  = u.NombreUsuario,
                Correo         = u.Correo,
                RolNombre      = u.NombreRol
            };
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Index(PerfilViewModel model)
        {
            var r = Guard(); if (r != null) return r;
            if (!ModelState.IsValid) return View(model);

            bool ok = UsuarioRepository.ActualizarPerfil(
                IdSesion.Value, model.NombreCompleto, model.NombreUsuario, model.Correo);

            if (ok)
            {
                Session["UsuarioNombre"] = model.NombreCompleto;
                Session["UsuarioCorreo"] = model.Correo;
                TempData["Exito"] = "Perfil actualizado correctamente.";
            }
            else
            {
                TempData["Error"] = "No se pudo actualizar el perfil.";
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult CambiarClave()
        {
            var r = Guard(); if (r != null) return r;
            return View(new CambiarClaveViewModel());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult CambiarClave(CambiarClaveViewModel model)
        {
            var r = Guard(); if (r != null) return r;
            if (!ModelState.IsValid) return View(model);

            bool ok = UsuarioRepository.CambiarClave(IdSesion.Value, model.ClaveActual, model.ClaveNueva);
            if (ok)
            {
                TempData["Exito"] = "Contrase&ntilde;a cambiada correctamente.";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("ClaveActual", "La contrase&ntilde;a actual no es correcta.");
            return View(model);
        }
    }
}
