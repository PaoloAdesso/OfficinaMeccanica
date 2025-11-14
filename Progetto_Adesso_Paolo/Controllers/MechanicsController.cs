using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Progetto_Adesso_Paolo.BLL.Interfaces;
using Progetto_Adesso_Paolo.BLL.Models;
using Progetto_Adesso_Paolo.Models;

namespace Progetto_Adesso_Paolo.Controllers
{
    public class MechanicsController : Controller
    {
        private readonly IMechanicService _service;
        private readonly IMapper _mapper;

        public MechanicsController(IMechanicService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        public IActionResult Index()
        {
            var items = _service.GetAll();
            var models = _mapper.Map<List<MechanicViewModel>>(items);
            return View(models);
        }

        public IActionResult Details(int id)
        {
            var item = _service.GetById(id);
            if (item == null) return NotFound();
            var model = _mapper.Map<MechanicViewModel>(item);
            return View(model);
        }

        public IActionResult Create()
        {
            return View(new MechanicViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Name,Certification,Phone")] MechanicViewModel mechanic)
        {
            if (mechanic == null) return BadRequest();
            if (!ModelState.IsValid) return View(mechanic);
            var entity = _mapper.Map<MechanicModel>(mechanic);
            _service.Add(entity);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var item = _service.GetById(id);
            if (item == null) return NotFound();
            var model = _mapper.Map<MechanicViewModel>(item);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("Id,Name,Certification,Phone")] MechanicViewModel mechanic)
        {
            if (mechanic == null) return BadRequest();
            if (id <= 0 || id != mechanic.Id) return BadRequest();
            if (!ModelState.IsValid) return View(mechanic);
            var entity = _mapper.Map<MechanicModel>(mechanic);
            _service.Update(entity);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var item = _service.GetById(id);
            if (item == null) return NotFound();
            var model = _mapper.Map<MechanicViewModel>(item);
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


