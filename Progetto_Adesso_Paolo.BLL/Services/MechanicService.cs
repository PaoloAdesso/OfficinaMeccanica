using AutoMapper;
using Progetto_Adesso_Paolo.BLL.Interfaces;
using Progetto_Adesso_Paolo.BLL.Models;
using Progetto_Adesso_Paolo.DAL.Entities;
using Progetto_Adesso_Paolo.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progetto_Adesso_Paolo.BLL.Services
{
    public class MechanicService : GenericService<MechanicModel, Mechanic>, IMechanicService
    {
        public MechanicService(IGenericRepository<Mechanic> repository, IMapper mapper) : base(repository, mapper)
        {
        }
    }
}

