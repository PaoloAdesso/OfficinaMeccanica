using System.ComponentModel.DataAnnotations;

namespace Progetto_Adesso_Paolo.Models
{
    public class VehicleViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La targa è obbligatoria")]
        [StringLength(15, MinimumLength = 2, ErrorMessage = "La targa deve essere tra 2 e 15 caratteri")]
        public string? LicensePlate { get; set; }

        [Required(ErrorMessage = "La marca è obbligatoria")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "La marca deve essere tra 2 e 50 caratteri")]
        public string? Manufacturer { get; set; }

        [Required(ErrorMessage = "Il modello è obbligatorio")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Il modello deve essere tra 1 e 50 caratteri")]
        public string? Model { get; set; }

        [Required(ErrorMessage = "L'anno è obbligatorio")]
        [Range(1900, 2100, ErrorMessage = "Inserire un anno valido")]
        public int Year { get; set; }
    }
}

