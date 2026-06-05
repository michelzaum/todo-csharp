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

  public Task UpdateTodoAsync(Guid id, UpdateTodoRequest request)
  {
    throw new NotImplementedException();
  }

  public Task DeleteTodoAsync(Guid id)
  {
    throw new NotImplementedException();
  }
}