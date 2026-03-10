using Microsoft.EntityFrameworkCore;

namespace HealthPoc;

public class TodoDbContext : DbContext
{
    public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options) { }
    public DbSet<Todo> Todos { get; set; } = null!;
}
