using TaskpadderApi.Interfaces;

namespace TaskpadderApi.Services;

public class TodoServices : ITaskService
{
    public Task CreateAsync(object request)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(int refId)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<object>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<object> GetAsync(int refId)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(int refId, object request)
    {
        throw new NotImplementedException();
    }
}