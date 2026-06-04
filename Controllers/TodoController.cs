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

      if (todos == null || todos.Any())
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
}
