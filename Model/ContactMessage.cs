using System.ComponentModel.DataAnnotations;

namespace PortafolioWeb.Model
{
    public class ContactMessage
    {
        [Required(ErrorMessage = "Ingresa tu nombre.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresa tu correo electrónico.")]
        [EmailAddress(ErrorMessage = "Ingresa un correo válido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresa un asunto.")]
        [StringLength(150)]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Escribe un mensaje.")]
        [StringLength(
            3000,
            MinimumLength = 10,
            ErrorMessage = "El mensaje debe tener entre 10 y 3000 caracteres."
        )]
        public string Message { get; set; } = string.Empty;
    }
}