using Actividad.Models;
using Actividad.Repositories;
using System.Web;
using System.Web.Http;

namespace Actividad.Controllers
{
    [RoutePrefix("api/solicitudes")]
    public class SolicitudesController : ApiController
    {
        [HttpGet, Route("")]
        public IHttpActionResult ObtenerTodas()
        {
            var solicitudes = SolicitudSoporteRepository.ObtenerTodas();
            return Ok(solicitudes);
        }

        [HttpGet, Route("{id:int}", Name = "ObtenerSolicitudPorId")]
        public IHttpActionResult ObtenerPorId(int id)
        {
            var solicitud = SolicitudSoporteRepository.ObtenerPorId(id);
            if (solicitud == null) return NotFound();
            return Ok(solicitud);
        }

        [HttpPost, Route("")]
        public IHttpActionResult Crear([FromBody] SolicitudSoporte solicitud)
        {
            if (solicitud == null) return BadRequest("No se recibieron datos.");
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Inyectar UsuarioId desde la sesion web
            var session = HttpContext.Current?.Session;
            if (session?["UsuarioId"] != null)
                solicitud.UsuarioId = (int)session["UsuarioId"];
            else
                solicitud.UsuarioId = 1;

            var creada = SolicitudSoporteRepository.Agregar(solicitud);
            return CreatedAtRoute("ObtenerSolicitudPorId", new { id = creada.Id }, creada);
        }

        [HttpPut, Route("{id:int}/estado")]
        public IHttpActionResult ActualizarEstado(int id, [FromBody] ActualizarEstadoRequest request)
        {
            if (request == null) return BadRequest("No se recibio el estado.");
            if (!ModelState.IsValid) return BadRequest(ModelState);

            bool ok = SolicitudSoporteRepository.ActualizarEstado(id, request.EstadoSolicitudId);
            if (!ok) return NotFound();

            return Ok(new { mensaje = "Estado actualizado.", id, estadoSolicitudId = request.EstadoSolicitudId });
        }

        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Eliminar(int id)
        {
            bool ok = SolicitudSoporteRepository.Eliminar(id);
            if (!ok) return NotFound();
            return Ok(new { mensaje = "Solicitud eliminada.", id });
        }
    }
}
