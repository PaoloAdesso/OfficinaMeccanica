using Progetto_Adesso_Paolo.DAL.Entities;

namespace Progetto_Adesso_Paolo.BLL.Models
{
    public class RepairOrderModel
    {
        public int Id { get; set; }
        public DateTime DateOpened { get; set; }
        public string Note { get; set; } = default!;
        public decimal EstimatedCost { get; set; }
        public int VehicleId { get; set; }
        public int MechanicId { get; set; }
    }
}

