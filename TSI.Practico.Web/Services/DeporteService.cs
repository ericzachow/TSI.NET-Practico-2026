using System;
using System.Collections.Generic;
using System.Linq;
using TSI.Practico.Web.Models;
using TSI.Practico.Web.Repositories;

namespace TSI.Practico.Web.Services
{
    public class DeporteService
    {
        public List<Deporte> ObtenerTodos(string filtro, int pagina, int tamanoPagina)
        {
            var query = MemoriaRepository.Deportes.AsQueryable();

            if (!string.IsNullOrEmpty(filtro))
            {
                query = query.Where(d => d.Nombre.Contains(filtro, StringComparison.OrdinalIgnoreCase));
            }

            // Paginación solicitada en la letra
            return query.Skip((pagina - 1) * tamanoPagina).Take(tamanoPagina).ToList();
        }

        public void Guardar(Deporte deporte)
        {
            // REGLA DE NEGOCIO: Validación basada en booleano y numérico
            if (deporte.EsOlimpico && deporte.CantidadJugadores <= 0)
            {
                throw new Exception("Un deporte olímpico debe tener una cantidad de jugadores válida.");
            }

            if (string.IsNullOrWhiteSpace(deporte.Nombre))
            {
                throw new Exception("El nombre del deporte es obligatorio.");
            }

            if (deporte.Id == 0)
            {
                deporte.Id = MemoriaRepository.Deportes.Count > 0
                             ? MemoriaRepository.Deportes.Max(d => d.Id) + 1
                             : 1;
                MemoriaRepository.Deportes.Add(deporte);
            }
            else
            {
                var index = MemoriaRepository.Deportes.FindIndex(d => d.Id == deporte.Id);
                if (index != -1) MemoriaRepository.Deportes[index] = deporte;
            }
        }

        public void Eliminar(int id)
        {
            var deporte = MemoriaRepository.Deportes.FirstOrDefault(d => d.Id == id);
            if (deporte != null) MemoriaRepository.Deportes.Remove(deporte);
        }
    }
}
