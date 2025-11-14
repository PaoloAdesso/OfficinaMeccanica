using System.ComponentModel.DataAnnotations;

namespace Progetto_Adesso_Paolo.Models
{
    public class MechanicViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Il nome del meccanico è obbligatorio")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Il nome deve essere tra 2 e 100 caratteri")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "La certificazione è obbligatoria")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "La certificazione deve essere tra 2 e 50 caratteri")]
        public string? Certification { get; set; }

        [Required]
        [Phone]
        [StringLength(12)]
        public string Phone { get; set; } = string.Empty;
    }
}
