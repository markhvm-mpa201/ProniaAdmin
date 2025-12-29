using Microsoft.EntityFrameworkCore;

namespace ProniaAdmin.Contexts;

public class AppDbContext : DbContext
{
    public DbSet<Shipping> Shippings { get; set; }

    public DbSet<Product> Products { get; set; }

    public DbSet<Category> Categories { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }
}
