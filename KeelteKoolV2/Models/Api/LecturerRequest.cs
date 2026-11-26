using System.ComponentModel.DataAnnotations;

namespace KeelteKoolV2.Models.Api
{
    // Andmed, mida API kaudu lektori loomisel/muutmisel saadetakse (POST ja PUT).
    // Valideerimisreeglite rikkumisel tagastab [ApiController] automaatselt 400 Bad Request.
    public class LecturerRequest
    {
        [Required(ErrorMessage = "Eesnimi on kohustuslik.")]
        [StringLength(100, MinimumLength = 1)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Perekonnanimi on kohustuslik.")]
        [StringLength(100, MinimumLength = 1)]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kvalifikatsioon on kohustuslik.")]
        [StringLength(200)]
        public string Qualifications { get; set; } = string.Empty;

        public string? UserID { get; set; }
    }
}