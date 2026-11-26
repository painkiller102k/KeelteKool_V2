using System.ComponentModel.DataAnnotations;

namespace KeelteKoolV2.Models.Api
{
    // Andmed, mida API kaudu keelekursuse loomisel/muutmisel saadetakse (POST ja PUT).
    // Valideerimisreeglite rikkumisel tagastab [ApiController] automaatselt 400 Bad Request.
    public class LanguageCourseRequest
    {
        [Required(ErrorMessage = "Nimetus on kohustuslik.")]
        [StringLength(100, MinimumLength = 1)]
        public string Nimetus { get; set; } = string.Empty;

        [Required(ErrorMessage = "Keel on kohustuslik.")]
        [StringLength(50, MinimumLength = 1)]
        public string Keel { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Tase { get; set; }

        [StringLength(1000)]
        public string? Kirjeldus { get; set; }
    }
}