using Microsoft.EntityFrameworkCore;
using ECommerceApp.Domain.Entities;

namespace ECommerceApp.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) {}

    public DbSet<Product> Products { get; set; }
}
