using System;
using System.Collections.Generic;
using System.Linq;
using TSI.Practico.Web.Models;
using TSI.Practico.Web.Repositories;

namespace TSI.Practico.Web.Services
{
    public class ConfederacionService
    {
        public List<Confederacion> ObtenerTodas(string filtro, int pagina, int tamanoPagina)
        {
            var query = MemoriaRepository.Confederaciones.AsQueryable();

            if (!string.IsNullOrEmpty(filtro))
            {
                query = query.Where(c => c.Nombre.Contains(filtro, StringComparison.OrdinalIgnoreCase));
            }

            return query.Skip((pagina - 1) * tamanoPagina).Take(tamanoPagina).ToList();
        }

        public void Guardar(Confederacion conf)
        {
            // REGLA DE NEGOCIO: Atributo numérico mayor a cero
            if (conf.AnioFundacion <= 0)
            {
                throw new Exception("Error: La confederación debe tener al menos 1 sede.");
            }

            // REGLA DE NEGOCIO: Texto obligatorio
            if (string.IsNullOrWhiteSpace(conf.Nombre))
            {
                throw new Exception("Error: El nombre es obligatorio.");
            }

            if (conf.Id == 0)
            {
                conf.Id = MemoriaRepository.Confederaciones.Count > 0
                         ? MemoriaRepository.Confederaciones.Max(c => c.Id) + 1
                         : 1;
                MemoriaRepository.Confederaciones.Add(conf);
            }
            else
            {
                var index = MemoriaRepository.Confederaciones.FindIndex(c => c.Id == conf.Id);
                if (index != -1) MemoriaRepository.Confederaciones[index] = conf;
            }
        }

        public void Eliminar(int id)
        {
            var conf = MemoriaRepository.Confederaciones.FirstOrDefault(c => c.Id == id);
            if (conf != null) MemoriaRepository.Confederaciones.Remove(conf);
        }
    }
}