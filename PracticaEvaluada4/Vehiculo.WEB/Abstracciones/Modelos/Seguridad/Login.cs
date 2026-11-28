using System.ComponentModel.DataAnnotations;

namespace Abstracciones.Modelos.Seguridad
{
    public class LoginBase
    {
        public string NombreUsuario { get; set; }
        public string PasswordHash { get; set; }

        [Required(ErrorMessage = "El correo es requerido")]
        [EmailAddress(ErrorMessage = "El formato del correo no es válido")]
        public string CorreoElectronico { get; set; }
    }

    public class Login : LoginBase
    {
        [Required]
        public Guid Id { get; set; }
    }

    public class LoginRequest : LoginBase
    {
        [Required(ErrorMessage = "La contraseña es requerida")]
        public string Password { get; set; }
    }
}
