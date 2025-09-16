namespace TaskpadderApi.Interfaces
{
    public interface ITaskService
    {
        Task<IEnumerable<Object>> GetAllAsync();

        Task<Object> GetAsync(int refId);

        Task CreateAsync(Object request);

        Task UpdateAsync(int refId, Object request);

        Task DeleteAsync(int refId);
    }
}