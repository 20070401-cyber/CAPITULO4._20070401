using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Capitulo_4_20070401.Pages
{
    public class IndexModel : PageModel
    {
       
        
         [BindProperty(SupportsGet = true)]
         public string nombre { get; set; }
        }
    }

