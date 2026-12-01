using Microsoft.EntityFrameworkCore;

public class Orza_Irina_Lab2Context(DbContextOptions<Orza_Irina_Lab2Context> options) : DbContext(options)
{
    public DbSet<Orza_Irina_Lab2.Models.Book> Book { get; set; } = default!;
    public DbSet<Orza_Irina_Lab2.Models.Publisher> Publisher { get; set; } = default!;
    public DbSet<Orza_Irina_Lab2.Models.Author> Author { get; set; } = default!;
    public DbSet<Orza_Irina_Lab2.Models.Category> Category { get; set; } = default!;
}
