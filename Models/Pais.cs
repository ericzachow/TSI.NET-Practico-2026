namespace TSI.Practico.Web.Models
{
    public class Pais    {
        public int Id { get; set; } // Numérico
        public string Nombre { get; set; } // String
        public DateTime FechaAfiliacion { get; set; } // Fecha
        public int ConfederacionId { get; set; } // Relación
    }
}
