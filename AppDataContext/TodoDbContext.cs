using Microsoft.EntityFrameworkCore;
using TodoAPI.Models;

namespace TodoAPI.AppDataContext;

public class TodoDbContext(DbContextOptions<TodoDbContext> options) : DbContext(options)
{
  public DbSet<Todo> Todos { get; set; }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<Todo>()
      .ToTable("TodoAPI")
      .HasKey(x => x.Id);
  }
}
