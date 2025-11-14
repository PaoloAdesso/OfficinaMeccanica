using System.ComponentModel.DataAnnotations;

namespace Progetto_Adesso_Paolo.Models
{
    public class RepairOrderViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La data di apertura è obbligatoria")]
        [DataType(DataType.Date)]
        public DateTime DateOpened { get; set; }

        [Required(ErrorMessage = "Il costo stimato è obbligatorio")]
        [Range(0, double.MaxValue, ErrorMessage = "Il costo stimato deve essere positivo")]
        public decimal EstimatedCost { get; set; }

        [Required(ErrorMessage = "L'ID del veicolo è obbligatorio")]
        public int VehicleId { get; set; }

        [Required(ErrorMessage = "L'ID del meccanico è obbligatorio")]
        public int MechanicId { get; set; }

    }
}
