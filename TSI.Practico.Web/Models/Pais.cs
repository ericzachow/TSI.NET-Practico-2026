namespace TSI.Practico.Web.Models
{
    public class Pais
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public DateTime FechaAfiliacion { get; set; }

        // El ID de la relación
        public int ConfederacionId { get; set; }

        // PROPIEDAD DE NAVEGACIÓN (Faltaba esto para el .Include)
        public virtual Confederacion Confederacion { get; set; }
    }
}