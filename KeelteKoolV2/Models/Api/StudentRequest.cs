using System.ComponentModel.DataAnnotations;

namespace KeelteKoolV2.Models.Api
{
    // Andmed, mida API kaudu õpilase loomisel/muutmisel saadetakse (POST ja PUT).
    // Valideerimisreeglite rikkumisel tagastab [ApiController] automaatselt 400 Bad Request.
    public class StudentRequest
    {
        [Required(ErrorMessage = "Eesnimi on kohustuslik.")]
        [StringLength(100, MinimumLength = 1)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Perekonnanimi on kohustuslik.")]
        [StringLength(100, MinimumLength = 1)]
        public string LastName { get; set; } = string.Empty;

        public string? UserID { get; set; }
    }
}