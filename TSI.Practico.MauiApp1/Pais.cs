using System;
using System.Collections.Generic;
using System.Text;

namespace TSI.Practico.MauiApp1
{
    // Cambiamos 'internal' por 'public' para que sea accesible desde toda la app
    public class Pais
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Confederacion { get; set; }
    }
}