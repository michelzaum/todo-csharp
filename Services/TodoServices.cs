using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TodoAPI.AppDataContext;
using TodoAPI.Contracts;
using TodoAPI.Interface;
using TodoAPI.Models;

namespace TodoAPI.Services;

public class TodoServices(TodoDbContext context, ILogger<TodoServices> logger, IMapper mapper) : ITodoServices
{
  public async Task<IEnumerable<Todo>> GetAllAsync()
  {
    var todos = await context.Todos.ToListAsync();

    if (todos == null)
    {
      throw new Exception("No Todo items found");
    }

    return todos;
  }

  public async Task<Todo> GetByIdAsync(Guid id)
  {
    var todo = await context.Todos.FindAsync(id);

    if (todo == null)
    {
      throw new KeyNotFoundException($"No todo item with id {id} found");
    }

    return todo;
  }

  public async Task CreateTodoAsync(CreateTodoRequest request)
  {
    try
    {
      var todo = mapper.Map<Todo>(request);
      todo.CreatedAt = DateTime.UtcNow;

      context.Todos.Add(todo);
      await context.SaveChangesAsync();
    }
    catch (Exception ex)
    {
      logger.LogError(ex, "An error occurred while creating the Todo item.");
      throw new Exception("An error occurred while creating the Todo item");
    }
  }

  public async Task UpdateTodoAsync(Guid id, UpdateTodoRequest request)
  {
    var todo = await context.Todos.FindAsync(id);

    if (todo == null)
    {
      throw new Exception($"Todo item with id {id} not found.");
    }
    
    await context.Todos
      .Where(todo => todo.Id == id)
      .ExecuteUpdateAsync(setters => setters
        .SetProperty(p => p.Title, request.Title)
        .SetProperty(p => p.Description, request.Description)
        .SetProperty(p => p.Priority, request.Priority)
        .SetProperty(p => p.IsComplete, request.IsComplete)
        .SetProperty(p => p.DueDate, request.DueDate)
        .SetProperty(p => p.UpdatedAt, DateTime.Now)
      );
  }

  public async Task DeleteTodoAsync(Guid id)
  {
    var todo = await context.Todos.FindAsync(id);

    if (todo != null)
    {
      context.Todos.Remove(todo);
      await context.SaveChangesAsync();
    }
    else
    {
      throw new Exception($"No item found with id {id}");
    }
  }
}
