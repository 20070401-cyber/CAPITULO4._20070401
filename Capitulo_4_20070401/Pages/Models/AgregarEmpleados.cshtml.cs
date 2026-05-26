using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Capitulo_4_20070401.Pages.Models
{
    public class AgregarEmpleadosModel : PageModel
    {
        [BindProperty]
        public Empleado Empleado {get; set; }
        public IActionResult OnPost()
        {
            return RedirectToPage("/Empleados/Index", new { Empleado. Nombre });
        }
    }
}
