namespace TaskpadderApi.Services;

using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TaskpadderApi.Data;
using TaskpadderApi.Interfaces;
using TaskpadderApi.Models;
using TaskpadderApi.Models.Entities;

public class TodoServices : ITodoServices
{
    private readonly TaskpadDbContext _context;
    private readonly ILogger<TodoServices> _logger;
    private readonly IMapper _mapper;

    public TodoServices(TaskpadDbContext context, ILogger<TodoServices> logger, IMapper mapper)
    {
        _context = context;
        _logger = logger;
        _mapper = mapper;
    }

    public async Task CreateAsync(object request)
    {
        try
        {
            TodoItem todo = _mapper.Map<TodoItem>(request);
            _context.Todos.Add(todo);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occured when creating todo item");
            throw new Exception("An error occured when creating todo item");
        }
    }

    public async Task DeleteAsync(int refId)
    {
        var todo = await _context.Todos.FindAsync(refId);
        if (todo != null)
        {
            _context.Todos.Remove(todo);
            await _context.SaveChangesAsync();
        }
        else
        {
            throw new Exception($"No item found with id {refId}");
        }
    }

    public async Task<IEnumerable<object>> GetAllAsync()
    {
        var todo = await _context.Todos.ToListAsync();

        if (todo == null)
        {
            throw new Exception("No todo items found.");
        }

        return todo;
    }

    public async Task<object> GetAsync(int refId)
    {
        var todo = await _context.Todos.FindAsync(refId);

        if (todo == null)
        {
            throw new Exception($"No todo item with reference id: {refId}");
        }

        return todo;
    }

    public async Task UpdateAsync(int refId, object request)
    {
        try
        {
            var todo = await _context.Todos.FindAsync(refId);

            if (todo == null)
            {
                throw new Exception($"Todo item with id {refId} is not found");
            }
            // todo.Title = request.Title ?? todo.Title;
            // todo.Description = request.Description ?? todo.Description;
            // todo.IsCompleted = request.IsCompleted ?? todo.IsCompleted;

            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"An error has occured with updating todo {refId}");
            throw;
        }
    }

    public async Task CreateTodoListAsync(CreateTodoListRequest request)
    {
        try
        {
            TodoList todoList = _mapper.Map<TodoList>(request);
            _context.TodoLists.Add(todoList);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occured when creating todo list.");
            throw new Exception("An error occured when creating todo list.");
        }
    }

    public async Task<IEnumerable<object>> GetAllTodoListAsync()
    {
        var todoList = await _context.TodoLists.ToListAsync();

        if (todoList == null)
        {
            throw new Exception("No todo list found.");
        }

        return todoList;
    }

    public async Task<object> GetTodoListAsync(int refId)
    {
        var todoList = await _context.TodoLists.FindAsync(refId);

        if (todoList == null)
        {
            throw new Exception($"No todo list with reference id: {refId}");
        }

        return todoList;
    }
}