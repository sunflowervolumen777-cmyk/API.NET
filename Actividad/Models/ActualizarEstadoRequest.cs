using System.ComponentModel.DataAnnotations;

namespace Actividad.Models
{
    public class ActualizarEstadoRequest
    {
        [Required(ErrorMessage = "El estado es obligatorio")]
        [Range(1, 3, ErrorMessage = "El estado debe ser 1 (Pendiente), 2 (En proceso) o 3 (Resuelto)")]
        public int EstadoSolicitudId { get; set; }
    }
}
