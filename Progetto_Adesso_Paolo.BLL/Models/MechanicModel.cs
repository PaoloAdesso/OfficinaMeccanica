using Progetto_Adesso_Paolo.DAL.Entities;

namespace Progetto_Adesso_Paolo.BLL.Models
{
    public class MechanicModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Certification { get; set; } = default!;
        public string Phone { get; set; } = default!;
    }
}

