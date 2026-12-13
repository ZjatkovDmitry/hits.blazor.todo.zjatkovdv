using Microsoft.EntityFrameworkCore;
using TodoServerApp.Data.Interfaces;

namespace TodoServerApp.Data.Services;

public class MSSQLDataService(ApplicationDbContext context) : IDataService
{
    public async Task<IEnumerable<TaskItem>> GetAllAsync()
    {
        return await context.TaskItems.AsNoTracking().OrderBy(task => task.Id).ToArrayAsync();
    }

    public Task<TaskItem?> GetTaskAsync(int id)
    {
        return context.TaskItems.AsNoTracking().FirstOrDefaultAsync(task => task.Id == id);
    }

    public async Task SaveAsync(TaskItem item)
    {
        if (item.Id == 0)
        {
            item.CreatedDate = DateTime.Now;
            context.TaskItems.Add(item);
        }
        else
        {
            var task = await context.TaskItems.FindAsync(item.Id)
                ?? throw new KeyNotFoundException("Задача не найдена.");

            task.Title = item.Title;
            task.Description = item.Description;
            task.FinishDate = item.FinishDate;
        }

        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var task = await context.TaskItems.FindAsync(id);
        if (task == null)
            return;

        context.TaskItems.Remove(task);
        await context.SaveChangesAsync();
    }
}
