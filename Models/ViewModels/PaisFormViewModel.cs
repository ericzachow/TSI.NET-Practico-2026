using Microsoft.AspNetCore.Mvc.Rendering;

namespace TSI.Practico.Web.Models.ViewModels
{
    public class PaisFormViewModel
    {
        public Pais Pais { get; set; }
        public IEnumerable<SelectListItem> Confederaciones
        {
            get; set;
        }
    }
}
