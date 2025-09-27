using Microsoft.AspNetCore.Mvc;
using TaskpadderApi.Interfaces;
using TaskpadderApi.Middlewares;
using TaskpadderApi.Models;

namespace TaskpadderApi.Controllers;

[ApiKeyAuth]
[ApiController]
[Route("api/[controller]")]
public class TodosController : ControllerBase
{
    private readonly ITodoServices _todoServices;

    public TodosController(ITodoServices todoServices)
    {
        _todoServices = todoServices;
    }

    [HttpPost]
    public async Task<IActionResult> CreateTodoListAsync(CreateTodoListRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            await _todoServices.CreateTodoListAsync(request);
            return Ok(new { message = "Todo list created successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Fail creating todo list", error = ex.Message });
        }

    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        try
        {
            var todo = await _todoServices.GetAllAsync();
            if (todo == null || !todo.Any())
            {
                return Ok(new { message = "No todo item" });
            }
            return Ok(new { message = "Todo item list", data = todo });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Fail getting todo list", error = ex.Message });
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        try
        {
            var todo = await _todoServices.GetAsync(id);
            if (todo == null)
            {
                return NotFound(new { message = $"No todo item with id {id}" });
            }

            return Ok(new { message = $"Success getting todo id {id}", data = todo });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = $"An error has occured getting todo : {id}", data = ex.Message });
        }
    }

    [HttpPost("{id:int}")]
    public async Task<IActionResult> UpdateTodoAsync(int id, UpdateTodoRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var todo = await _todoServices.GetAsync(id);

            if (todo == null)
            {
                return NotFound(new { message = $"Todo {id} not found" });
            }

            await _todoServices.UpdateAsync(id, request);

            return Ok(new { message = $"Success updating todo {id}" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = $"An error has occured updating todo with id {id}", data = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTodoAsync(int id)
    {
        try
        {
            await _todoServices.DeleteAsync(id);
            return Ok(new { message = $"Todo with id {id} is successfully deleted" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = $"An error occured while deleting todo {id}", data = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAllTodoListAsync()
    {
        try
        {
            var todoList = await _todoServices.GetAllTodoListAsync();
            if (todoList == null || !todoList.Any())
            {
                return Ok(new { message = "No todo list" });
            }
            return Ok(new { message = "Todo list", data = todoList });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Fail getting todo list", error = ex.Message });
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetTodoListByIdAsync(int id)
    {
        try
        {
            var todoList = await _todoServices.GetTodoListAsync(id);
            if (todoList == null)
            {
                return NotFound(new { message = $"No todo list with id {id}" });
            }

            return Ok(new { message = $"Success getting todo id {id}", data = todoList });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = $"An error has occured getting todo list: {id}", data = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateTodoAsync(CreateTodoRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            await _todoServices.CreateAsync(request);
            return Ok(new { message = "Todo created successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Fail creating todo item", error = ex.Message });
        }

    }
}