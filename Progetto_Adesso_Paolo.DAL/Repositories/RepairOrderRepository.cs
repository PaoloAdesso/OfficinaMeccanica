using Progetto_Adesso_Paolo.DAL.Interfaces;
using Progetto_Adesso_Paolo.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progetto_Adesso_Paolo.DAL.Repositories
{
    public class RepairOrderRepository : GenericRepository<RepairOrder>, IRepairOrderRepository
    {
        public RepairOrderRepository(AppDbContext db) : base(db)
        {
            
        }
    }
}
