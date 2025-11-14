using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progetto_Adesso_Paolo.DAL.Entities
{
    public class RepairOrder
    {
        public int Id { get; set; }
        public DateTime DateOpened { get; set; }
        public string Note { get; set; } = default!;
        public decimal EstimatedCost { get; set; }
        public int VehicleId { get; set; }
        public Vehicle Vehicle { get; set; } = default!;
        public int MechanicId { get; set; }
        public Mechanic Mechanic { get; set; } = default!;

    }
}
