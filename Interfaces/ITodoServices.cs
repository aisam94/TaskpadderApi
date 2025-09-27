using TaskpadderApi.Models;

namespace TaskpadderApi.Interfaces;

public interface ITodoServices
{
    Task<IEnumerable<Object>> GetAllAsync();

    Task<Object> GetAsync(int refId);

    Task CreateAsync(Object request);

    Task UpdateAsync(int refId, Object request);

    Task DeleteAsync(int refId);

    Task CreateTodoListAsync(CreateTodoListRequest request);

    Task<IEnumerable<Object>> GetAllTodoListAsync();

    Task<Object> GetTodoListAsync(int refId);
}