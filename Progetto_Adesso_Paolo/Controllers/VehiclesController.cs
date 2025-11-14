using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Progetto_Adesso_Paolo.BLL.Interfaces;
using Progetto_Adesso_Paolo.BLL.Models;
using Progetto_Adesso_Paolo.Models;

namespace Progetto_Adesso_Paolo.Controllers
{
    public class VehiclesController : Controller
    {
        private readonly IVehicleService _service;
        private readonly IMapper _mapper;

        public VehiclesController(IVehicleService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        public IActionResult Index()
        {
            var items = _service.GetAll();
            var models = _mapper.Map<List<VehicleViewModel>>(items);
            return View(models);
        }

        public IActionResult Details(int id)
        {
            var item = _service.GetById(id);
            if (item == null) return NotFound();
            var model = _mapper.Map<VehicleViewModel>(item);
            return View(model);
        }

        public IActionResult Create()
        {
            return View(new VehicleViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("LicensePlate,Manufacturer,Model,Year")] VehicleViewModel vehicle)
        {
            if (vehicle == null) return BadRequest();
            if (!ModelState.IsValid) return View(vehicle);
            var entity = _mapper.Map<VehicleModel>(vehicle);
            _service.Add(entity);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var item = _service.GetById(id);
            if (item == null) return NotFound();
            var model = _mapper.Map<VehicleViewModel>(item);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("Id,LicensePlate,Manufacturer,Model,Year")] VehicleViewModel vehicle)
        {
            if (vehicle == null) return BadRequest();
            if (id <= 0 || id != vehicle.Id) return BadRequest();
            if (!ModelState.IsValid) return View(vehicle);
            var entity = _mapper.Map<VehicleModel>(vehicle);
            _service.Update(entity);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var item = _service.GetById(id);
            if (item == null) return NotFound();
            var model = _mapper.Map<VehicleViewModel>(item);
            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _service.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}




