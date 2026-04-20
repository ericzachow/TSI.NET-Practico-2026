namespace TSI.Practico.Web.Models
{
    public class Confederacion
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Region { get; set; }

        // Agrega esta línea para que la vista la reconozca
        public int AnioFundacion { get; set; }
    }
    
    }
