using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TSI.Practico.Web.Models;
using TSI.Practico.Web.Models.ViewModels;
using TSI.Practico.Web.Repositories;
using TSI.Practico.Web.Services;
using TSI.Practico.Web.Data;

namespace TSI.Practico.Web.Controllers
{
    public class PaisController : Controller
    {
        private readonly PaisService _service;
        private readonly ApplicationDbContext _context;

        public PaisController(ApplicationDbContext context)
        {
            _context = context;
            _service = new PaisService(context); // Le pasamos el contexto al servicio
        }

        public IActionResult Index(string buscar, int pagina = 1)
        {
            int registrosPorPagina = 5;
            var modelo = _service.ObtenerPaises(buscar, pagina, registrosPorPagina);
            ViewBag.FiltroActual = buscar;
            ViewBag.PaginaActual = pagina;
            return View(modelo);
        }

        public IActionResult Create()
        {
            var viewModel = new PaisFormViewModel
            {
                Pais = new Pais { FechaAfiliacion = DateTime.Now },
                Confederaciones = ObtenerConfederaciones()
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PaisFormViewModel model)
        {
            // Forzamos la validación solo de lo que nos importa
            if (model.Pais != null && !string.IsNullOrEmpty(model.Pais.Nombre))
            {
                _service.Guardar(model.Pais);
                return RedirectToAction(nameof(Index));
            }

            // Si falla, recargamos el combo
            model.Confederaciones = ObtenerConfederaciones();
            return View(model);
        }

        public IActionResult Edit(int id)
        {
            var pais = _service.ObtenerPaises("", 1, 1000).FirstOrDefault(p => p.Id == id);
            if (pais == null) return NotFound();

            return View(new PaisFormViewModel
            {
                Pais = pais,
                Confederaciones = ObtenerConfederaciones()
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(PaisFormViewModel model)
        {
            if (model.Pais != null && model.Pais.Id > 0)
            {
                _service.Guardar(model.Pais);
                return RedirectToAction(nameof(Index));
            }

            model.Confederaciones = ObtenerConfederaciones();
            return View(model);
        }

        // ASEGÚRATE DE QUE ESTE MÉTODO EXISTA PARA EL ERROR 404
        public IActionResult Delete(int id)
        {
            _service.Eliminar(id);
            return RedirectToAction(nameof(Index));
        }

        private IEnumerable<SelectListItem> ObtenerConfederaciones()
        {
            return MemoriaRepository.Confederaciones.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Nombre
            });
        }
    }
}