using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TodoAPI.Models;

namespace TodoAPI.AppDataContext;

public class TodoDbContext(IOptions<DbSettings> dbSettings) : DbContext
{
  private readonly DbSettings _dbSettings = dbSettings.Value;
  
  // DbSet property to represent the Todo Table
  public DbSet<Todo> Todos { get; set; }
  
  // Configure the database provider and connection string
  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
  {
    optionsBuilder.UseSqlServer(_dbSettings.ConnectionString);
  }
  
  // Configuring the model for the Todo entity
  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<Todo>()
      .ToTable("TodoAPI")
      .HasKey(x => x.Id); // Here we are defining the primary key
  }
}
