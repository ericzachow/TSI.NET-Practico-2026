using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using TSI.Practico.Web.Models;
using TSI.Practico.Web.Repositories;
using TSI.Practico.Web.Services;

namespace TSI.Practico.Web.Controllers
{
    public class ConfederacionController : Controller
    {
        private readonly ConfederacionService _service = new ConfederacionService();

        // Acción principal: Listado con búsqueda y paginación
        public IActionResult Index(string buscar, int pagina = 1)
        {
            int registrosPorPagina = 5;

            // Si la página llega como 0 o menos por error, la seteamos en 1
            if (pagina < 1) pagina = 1;

            var modelo = _service.ObtenerTodas(buscar, pagina, registrosPorPagina);

            // Aseguramos que la vista reciba al menos una lista vacía
            if (modelo == null)
            {
                modelo = new List<Confederacion>();
            }

            ViewBag.FiltroActual = buscar;
            ViewBag.PaginaActual = pagina;

            return View(modelo);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // Previene ataques de falsificación de solicitud
        public IActionResult Create(Confederacion conf)
        {
            // Verifica si los datos básicos cumplen con el modelo (ej: campos obligatorios)
            if (!ModelState.IsValid)
            {
                return View(conf);
            }
            try
            {
                _service.Guardar(conf);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Aquí se capturan las reglas de negocio de la capa de servicios
                ModelState.AddModelError("", ex.Message);
                return View(conf);
            }
        }

        public IActionResult Delete(int id)
        {
            // Opcional: Podrías verificar si la confederación tiene países asignados 
            // antes de borrar, como una regla de negocio adicional.
            _service.Eliminar(id);
            return RedirectToAction(nameof(Index));
        }
        // 1. Muestra el formulario con los datos cargados (GET)
        public IActionResult Edit(int id)
        {
            var Confederacion = MemoriaRepository.Confederaciones.FirstOrDefault(d => d.Id == id);
            if (Confederacion == null) return NotFound();

            return View(Confederacion);
        }

        // 2. Recibe los datos editados y los guarda (POST)
        [HttpPost]
        public IActionResult Edit(Confederacion confederacion)
        {
            if (ModelState.IsValid)
            {
                _service.Guardar(confederacion); // Asegúrate que tu servicio reciba una Confederacion
                return RedirectToAction(nameof(Index));
            }
            return View(confederacion);
        }

    }
}