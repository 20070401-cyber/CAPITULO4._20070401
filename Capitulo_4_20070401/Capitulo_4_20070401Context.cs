using Microsoft.EntityFrameworkCore;

public class Capitulo_4_20070401Context(DbContextOptions<Capitulo_4_20070401Context> options) : DbContext(options)
{
    public DbSet<Capitulo_4_20070401.Pages.Models.Empleado> Empleado { get; set; } = default!;
}
