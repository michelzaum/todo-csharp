using Microsoft.AspNetCore.Mvc;
using TodoAPI.Contracts;
using TodoAPI.Interface;

namespace TodoAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoController(ITodoServices todoServices) : ControllerBase
{
  [HttpPost]
  public async Task<IActionResult> CreateTodoAsync(CreateTodoRequest request)
  {
    if (!ModelState.IsValid)
    {
      return BadRequest(ModelState);
    }

    try
    {
      await todoServices.CreateTodoAsync(request);
      return Ok(new { message = "Todo created" });
    }
    catch (Exception ex)
    {
      return StatusCode(500, new { message = "An error occurred while creating Todo item", error = ex.Message });
    }
  }

  [HttpGet]
  public async Task<IActionResult> GetAllAsync()
  {
    try
    {
      var todos = await todoServices.GetAllAsync();

      if (todos == null)
      {
        return Ok(new { message = "No Todo items found" });
      }

      return Ok(new { message = "Successfully retrieved all Todo items", data = todos });
    }
    catch (Exception ex)
    {
      return StatusCode(500, new { message = "An error occurred while retrieving all Todos", error = ex.Message });
    }
  }

  [HttpGet("{id:guid}")]
  public async Task<IActionResult> GetByIdAsync(Guid id)
  {
    try
    {
      var todo = await todoServices.GetByIdAsync(id);

      if (todo == null)
      {
        return NotFound(new { message = $"No Todo item with Id {id} found." });
      }

      return Ok(new { message = $"Successfully retrieved Todo item with Id {id}.", data = todo });
    }
    catch (Exception ex)
    {
      return StatusCode(500, new { message = $"An error occurred while retrieving the Todo item with Id {id}.", error = ex.Message });
    }
  }

  [HttpPut("{id:guid}")]
  public async Task<IActionResult> UpdateTodoAsync(Guid id, UpdateTodoRequest request)
  {
    if (!ModelState.IsValid)
    {
      return BadRequest(ModelState);
    }

    try
    {
      var todo = await todoServices.GetByIdAsync(id);
      if (todo == null)
      {
        return NotFound(new { message = $" Todo Item  with id {id} successfully updated" });
      }

      await todoServices.UpdateTodoAsync(id, request);
      return Ok(new { message = $" Todo Item  with id {id} successfully updated" });
    }
    catch (Exception ex)
    {
      return StatusCode(500, new { message = $"An error occurred while updating blog post with id {id}", error = ex.Message });
    }
  }

  [HttpDelete("{id:guid}")]
  public async Task<IActionResult> DeleteTodoAsync(Guid id)
  {
    try
    {
      await todoServices.DeleteTodoAsync(id);
      return Ok(new { message = $"Todo item with id {id} successfully deleted" });
    }
    catch (Exception ex)
    {
      return StatusCode(500, new { message = $"An error occurred while deleting Todo item with id {id}", error = ex.Message });
    }
  }
}
