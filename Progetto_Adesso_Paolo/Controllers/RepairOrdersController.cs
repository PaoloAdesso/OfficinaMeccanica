using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Progetto_Adesso_Paolo.BLL.Interfaces;
using Progetto_Adesso_Paolo.BLL.Models;
using Progetto_Adesso_Paolo.Models;

namespace Progetto_Adesso_Paolo.Controllers
{
    public class RepairOrdersController : Controller
    {
        private readonly IRepairOrderService _service;
        private readonly IVehicleService _vehicleService;
        private readonly IMechanicService _mechanicService;
        private readonly IMapper _mapper;

        public RepairOrdersController(
            IRepairOrderService service,
            IVehicleService vehicleService,
            IMechanicService mechanicService,
            IMapper mapper)
        {
            _service = service;
            _vehicleService = vehicleService;
            _mechanicService = mechanicService;
            _mapper = mapper;
        }

        public IActionResult Index()
        {
            var items = _service.GetAll();
            var models = _mapper.Map<List<RepairOrderViewModel>>(items);
            return View(models);
        }

        public IActionResult Details(int id)
        {
            var item = _service.GetById(id);
            if (item == null) return NotFound();
            var model = _mapper.Map<RepairOrderViewModel>(item);
            return View(model);
        }

        public IActionResult Create()
        {
            PopulateDropdowns();
            return View(new RepairOrderViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("DateOpened,Note,EstimatedCost,VehicleId,MechanicId")] RepairOrderViewModel order)
        {
            if (order == null) return BadRequest();
            if (!ModelState.IsValid)
            {
                PopulateDropdowns();
                return View(order);
            }
            var item = _mapper.Map<RepairOrderModel>(order);
            _service.Add(item);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var item = _service.GetById(id);
            if (item == null) return NotFound();
            var model = _mapper.Map<RepairOrderViewModel>(item);
            PopulateDropdowns();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("Id,DateOpened,Note,EstimatedCost,VehicleId,MechanicId")] RepairOrderViewModel order)
        {
            if (order == null) return BadRequest();
            if (id <= 0 || id != order.Id) return BadRequest();
            if (!ModelState.IsValid)
            {
                PopulateDropdowns();
                return View(order);
            }
            var item = _mapper.Map<RepairOrderModel>(order);
            _service.Update(item);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var item = _service.GetById(id);
            if (item == null) return NotFound();
            var model = _mapper.Map<RepairOrderViewModel>(item);
            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _service.Delete(id);
            return RedirectToAction(nameof(Index));
        }

        private void PopulateDropdowns()
        {
            var vehicles = _vehicleService.GetAll().ToList();
            var mechanics = _mechanicService.GetAll().ToList();
            ViewBag.VehicleId = new SelectList(vehicles, "Id", "LicensePlate");
            ViewBag.MechanicId = new SelectList(mechanics, "Id", "Name");
        }
    }
}



