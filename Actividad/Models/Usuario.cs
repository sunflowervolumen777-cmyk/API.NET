using System;
using System.ComponentModel.DataAnnotations;

namespace Actividad.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public int RolId { get; set; }
        public string NombreRol { get; set; }

        [Required(ErrorMessage = "El nombre completo es obligatorio")]
        [StringLength(100)]
        public string NombreCompleto { get; set; }

        [Required(ErrorMessage = "El nombre de usuario es obligatorio")]
        [StringLength(50)]
        public string NombreUsuario { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de correo invalido")]
        [StringLength(100)]
        public string Correo { get; set; }

        public string ClaveHash { get; set; }
        public bool Estado { get; set; } = true;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }

    public class LoginViewModel
    {
        [Required(ErrorMessage = "El usuario o correo es obligatorio")]
        public string NombreUsuario { get; set; }

        [Required(ErrorMessage = "La contrasena es obligatoria")]
        [DataType(DataType.Password)]
        public string Clave { get; set; }
    }

    public class RegisterViewModel
    {
        [Required(ErrorMessage = "El nombre completo es obligatorio")]
        [StringLength(100)]
        public string NombreCompleto { get; set; }

        [Required(ErrorMessage = "El nombre de usuario es obligatorio")]
        [StringLength(50)]
        public string NombreUsuario { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de correo invalido")]
        public string Correo { get; set; }

        [Required(ErrorMessage = "La contrasena es obligatoria")]
        [MinLength(6, ErrorMessage = "Minimo 6 caracteres")]
        [DataType(DataType.Password)]
        public string Contrasena { get; set; }

        [Required(ErrorMessage = "Confirme la contrasena")]
        [Compare("Contrasena", ErrorMessage = "Las contrasenas no coinciden")]
        [DataType(DataType.Password)]
        public string ConfirmarContrasena { get; set; }
    }

    public class PerfilViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre completo es obligatorio")]
        [StringLength(100)]
        public string NombreCompleto { get; set; }

        [Required(ErrorMessage = "El nombre de usuario es obligatorio")]
        [StringLength(50)]
        public string NombreUsuario { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de correo invalido")]
        [StringLength(100)]
        public string Correo { get; set; }

        public string RolNombre { get; set; }
    }

    public class CambiarClaveViewModel
    {
        [Required(ErrorMessage = "La contrasena actual es obligatoria")]
        [DataType(DataType.Password)]
        public string ClaveActual { get; set; }

        [Required(ErrorMessage = "La nueva contrasena es obligatoria")]
        [MinLength(6, ErrorMessage = "Minimo 6 caracteres")]
        [DataType(DataType.Password)]
        public string ClaveNueva { get; set; }

        [Required(ErrorMessage = "Confirme la contrasena")]
        [Compare("ClaveNueva", ErrorMessage = "Las contrasenas no coinciden")]
        [DataType(DataType.Password)]
        public string ConfirmarClave { get; set; }
    }
}
