using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Capitulo_4_20070401.Pages.Models;

namespace Capitulo_4_20070401.Pages.EmpleadoPages;

public class IndexModel : PageModel
{
    private readonly Capitulo_4_20070401Context _context;

    public IndexModel(Capitulo_4_20070401Context context)
    {
        _context = context;
    }

    public IList<Empleado> Empleado { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Empleado = await _context.Empleado.ToListAsync();
    }
}
