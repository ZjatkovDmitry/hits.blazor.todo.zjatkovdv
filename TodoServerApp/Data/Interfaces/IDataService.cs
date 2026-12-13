namespace TodoServerApp.Data.Interfaces;

public interface IDataService
{
    Task<IEnumerable<TaskItem>> GetAllAsync();
    Task<TaskItem?> GetTaskAsync(int id);
    Task SaveAsync(TaskItem item);
    Task DeleteAsync(int id);
}
