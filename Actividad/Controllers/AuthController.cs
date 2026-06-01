using Actividad.Models;
using Actividad.Repositories;
using System.Web.Mvc;

namespace Actividad.Controllers
{
    public class AuthController : Controller
    {
        [HttpGet]
        public ActionResult Login()
        {
            if (Session["UsuarioId"] != null)
                return RedirectToAction("Crear", "Solicitud");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var usuario = UsuarioRepository.Login(model.NombreUsuario, model.Clave);
            if (usuario == null)
            {
                ModelState.AddModelError("", "Usuario o contrase\u00f1a incorrectos, o usuario inactivo.");
                return View(model);
            }

            Session["UsuarioId"] = usuario.Id;
            Session["UsuarioNombre"] = usuario.NombreCompleto;
            Session["UsuarioCorreo"] = usuario.Correo;
            Session["UsuarioRol"] = usuario.NombreRol;

            return RedirectToAction("Crear", "Solicitud");
        }

        [HttpGet]
        public ActionResult Register()
        {
            if (Session["UsuarioId"] != null)
                return RedirectToAction("Crear", "Solicitud");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            if (UsuarioRepository.ExisteCorreo(model.Correo))
            {
                ModelState.AddModelError("", "El correo ya est\u00e1 registrado.");
                return View(model);
            }

            var nuevo = new Usuario
            {
                RolId = 3,
                NombreCompleto = model.NombreCompleto,
                NombreUsuario = model.NombreUsuario,
                Correo = model.Correo,
                Estado = true
            };

            bool creado = UsuarioRepository.Crear(nuevo, model.Contrasena);
            if (!creado)
            {
                ModelState.AddModelError("", "Error al registrar. Int\u00e9ntelo de nuevo.");
                return View(model);
            }

            Session["UsuarioId"] = nuevo.Id;
            Session["UsuarioNombre"] = nuevo.NombreCompleto;
            Session["UsuarioCorreo"] = nuevo.Correo;
            Session["UsuarioRol"] = "Usuario";

            return RedirectToAction("Crear", "Solicitud");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login", "Auth");
        }
    }
}