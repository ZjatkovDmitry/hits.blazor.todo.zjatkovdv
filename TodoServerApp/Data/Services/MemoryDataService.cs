using TodoServerApp.Data.Interfaces;

namespace TodoServerApp.Data.Services;

public class MemoryDataService : IDataService
{
    private static readonly List<TaskItem> tasks =
    [
        new() { Id = 1, Title = "Задача 1", Description = "Описание задачи 1", CreatedDate = DateTime.Now },
        new() { Id = 2, Title = "Задача 2", Description = "Описание задачи 2", CreatedDate = DateTime.Now },
        new() { Id = 3, Title = "Задача 3", Description = "Описание задачи 3", CreatedDate = DateTime.Now }
    ];
    private static int nextId = 4;

    public async Task<IEnumerable<TaskItem>> GetAllAsync()
    {
        await Task.Delay(1000);
        lock (tasks)
        {
            return tasks.ToArray();
        }
    }

    public Task<TaskItem?> GetTaskAsync(int id)
    {
        lock (tasks)
        {
            return Task.FromResult(tasks.FirstOrDefault(task => task.Id == id));
        }
    }

    public Task SaveAsync(TaskItem item)
    {
        lock (tasks)
        {
            if (item.Id == 0)
            {
                item.Id = nextId++;
                item.CreatedDate = DateTime.Now;
                tasks.Add(item);
            }
            else
            {
                var index = tasks.FindIndex(task => task.Id == item.Id);
                if (index < 0)
                    throw new KeyNotFoundException("Задача не найдена.");

                item.CreatedDate = tasks[index].CreatedDate;
                tasks[index] = item;
            }
        }
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        lock (tasks)
        {
            tasks.RemoveAll(task => task.Id == id);
        }
        return Task.CompletedTask;
    }
}
