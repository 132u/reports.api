using Microsoft.EntityFrameworkCore;
using Reports.Domain.Entities;

namespace Reports.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Report> Reports => Set<Report>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
}
