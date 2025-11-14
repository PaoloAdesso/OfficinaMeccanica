using AutoMapper;
using Progetto_Adesso_Paolo.DAL.Entities;
using Progetto_Adesso_Paolo.BLL.Models;
using Progetto_Adesso_Paolo.Models;

namespace Progetto_Adesso_Paolo.Configurations
{
    public class AutoMapperConfiguration : Profile
    {
        public AutoMapperConfiguration()
        {
            // Entities <=> BLL Models
            CreateMap<Vehicle, VehicleModel>().ReverseMap();
            CreateMap<Mechanic, MechanicModel>().ReverseMap();
            CreateMap<RepairOrder, RepairOrderModel>().ReverseMap();

            // BLL Models <=> ViewModels
            CreateMap<VehicleModel, VehicleViewModel>().ReverseMap();
            CreateMap<MechanicModel, MechanicViewModel>().ReverseMap();
            CreateMap<RepairOrderModel, RepairOrderViewModel>().ReverseMap();
        }
    }
}
