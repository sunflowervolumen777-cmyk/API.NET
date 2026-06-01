using System;
using System.ComponentModel.DataAnnotations;

namespace Actividad.Models
{
    public class SolicitudSoporte
    {
        public SolicitudSoporte()
        {
            EstadoSolicitudId = 1; // Pendiente por defecto
            FechaRegistro = DateTime.Now;
        }

        public int Id { get; set; }

        [Required(ErrorMessage = "El usuario es obligatorio")]
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "El nombre completo es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres")]
        public string NombreCompleto { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "El correo debe tener un formato válido")]
        public string Correo { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un área solicitante")]
        public int AreaSolicitanteId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un tipo de problema")]
        public int TipoProblemaId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una prioridad")]
        public int PrioridadId { get; set; }

        public int EstadoSolicitudId { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria")]
        [MinLength(10, ErrorMessage = "La descripción debe tener al menos 10 caracteres")]
        [MaxLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "La fecha de solicitud es obligatoria")]
        public DateTime FechaSolicitud { get; set; }

        public DateTime FechaRegistro { get; set; }

        // Campos de solo lectura para mostrar en tabla (JOIN)
        public string AreaSolicitante { get; set; }
        public string TipoProblema { get; set; }
        public string Prioridad { get; set; }
        public string EstadoSolicitud { get; set; }
    }
}
