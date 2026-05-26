using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Capitulo_4_20070401.Pages.Models;

namespace Capitulo_4_20070401.Pages.EmpleadoPages;

public class CreateModel : PageModel
{
    private readonly Capitulo_4_20070401Context _context;

    public CreateModel(Capitulo_4_20070401Context context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public Empleado Empleado { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Empleado.Add(Empleado);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
