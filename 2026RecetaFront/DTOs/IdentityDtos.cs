using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace _2026RecetaFront.DTOs
{
    public class CredencialesUsuario
    {
        [Required(ErrorMessage = "El email es requerido.")]
        [EmailAddress(ErrorMessage = "El email no es válido.")]

        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es requerida.")]
        [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
        public string Password { get; set; } = string.Empty;
    }

    public class RespuestaAutenticacion
    {
        [JsonPropertyName("token")]
        public string Token { get; set; } = string.Empty;

        [JsonPropertyName("expiration")]
        public DateTime Expiracion { get; set; }

        [JsonPropertyName("userId")]
        public string UsuarioId { get; set; } = string.Empty;
    }

    public class IdentityDtos
    {

    }
}
