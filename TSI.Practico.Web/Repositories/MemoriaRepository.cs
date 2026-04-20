using System.Collections.Generic;
using TSI.Practico.Web.Models;

namespace TSI.Practico.Web.Repositories
{
    public class MemoriaRepository
    {
        // Listas estáticas para persistencia en memoria durante la ejecución
        public static List<Pais> Paises = new List<Pais>();
        public static List<Confederacion> Confederaciones = new List<Confederacion>();
        public static List<Deporte> Deportes = new List<Deporte>();

        // El constructor estático DEBE estar dentro de las llaves de la clase
        static MemoriaRepository()
        {
            // Datos iniciales para que el desplegable no aparezca vacío
            if (Confederaciones.Count == 0)
            {
                // Usa AnioFundacion aquí
                Confederaciones.Add(new Confederacion { Id = 1, Nombre = "CONMEBOL", Region = "Sudamérica", AnioFundacion = 1916 });
                Confederaciones.Add(new Confederacion { Id = 2, Nombre = "UEFA", Region = "Europa", AnioFundacion = 1954 });
            }

            if (Deportes.Count == 0)
            {
                Deportes.Add(new Deporte { Id = 1, Nombre = "Fútbol", EsOlimpico = true, CantidadJugadores = 11 });
            }
        }
    }
}
