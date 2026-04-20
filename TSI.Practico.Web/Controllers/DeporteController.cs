using Microsoft.AspNetCore.Mvc;
using System;
using TSI.Practico.Web.Models;
using TSI.Practico.Web.Repositories;
using TSI.Practico.Web.Services;

namespace TSI.Practico.Web.Controllers
{
    public class DeporteController : Controller
    {
        private readonly DeporteService _service = new DeporteService();

        public IActionResult Index(string buscar, int pagina = 1)
        {
            int registrosPorPagina = 5;
            var modelo = _service.ObtenerTodos(buscar, pagina, registrosPorPagina);

            ViewBag.FiltroActual = buscar;
            ViewBag.PaginaActual = pagina;

            return View(modelo);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Deporte deporte)
        {
            try
            {
                _service.Guardar(deporte);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(deporte);
            }
        }

        public IActionResult Delete(int id)
        {
            _service.Eliminar(id);
            return RedirectToAction(nameof(Index));
        }
        // 1. Muestra el formulario con los datos cargados (GET)
        public IActionResult Edit(int id)
        {
            var deporte = MemoriaRepository.Deportes.FirstOrDefault(d => d.Id == id);
            if (deporte == null) return NotFound();

            return View(deporte);
        }

        // 2. Recibe los datos editados y los guarda (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Deporte objeto)
        {
            if (ModelState.IsValid)
            {
                // El servicio debe buscar el ID y reemplazar los datos
                _service.Guardar(objeto);
                return RedirectToAction(nameof(Index));
            }
            return View(objeto);
        }

    }






}

