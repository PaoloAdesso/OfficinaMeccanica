using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progetto_Adesso_Paolo.DAL.Entities
{
    public class Mechanic
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Certification { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public ICollection<RepairOrder> RepairOrders { get; set; } = new List<RepairOrder>();
    }
}
