using Microsoft.EntityFrameworkCore;
using TSI.Practico.Web.Data;
using TSI.Practico.Web.Models;

namespace TSI.Practico.Web.Services
{
    public class PaisService
    {
        private readonly ApplicationDbContext _context;

        public PaisService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Pais> ObtenerPaises(string filtro, int pagina, int tamanoPagina)
        {
            var query = _context.Paises.AsQueryable();

            if (!string.IsNullOrEmpty(filtro))
            {
                query = query.Where(p => p.Nombre.Contains(filtro));
            }

            return query.OrderBy(p => p.Nombre)
                        .Skip((pagina - 1) * tamanoPagina)
                        .Take(tamanoPagina)
                        .ToList();
        }

        public void Guardar(Pais pais)
        {
            if (pais.Id == 0)
                _context.Paises.Add(pais);
            else
                _context.Paises.Update(pais);

            _context.SaveChanges();
        }

        public void Eliminar(int id)
        {
            var pais = _context.Paises.Find(id);
            if (pais != null)
            {
                _context.Paises.Remove(pais);
                _context.SaveChanges();
            }
        }
    }
}