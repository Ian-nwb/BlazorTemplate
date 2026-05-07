using Microsoft.EntityFrameworkCore;
using BlazorFullStackp.Models;

namespace BlazorFullStackp.Data;

public class AppDbContext : DbContext {
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
}