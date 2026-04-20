namespace TSI.Practico.Web.Models
{
    public class Deporte    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public bool EsOlimpico { get; set; } // Booleano
        public int CantidadJugadores { get; set; } // Numérico
    }
}
