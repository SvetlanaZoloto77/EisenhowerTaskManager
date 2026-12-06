using SQLite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EisenhowerTaskManager;

public class TaskDatabase
{
    SQLiteAsyncConnection Database;

    public TaskDatabase() { }

    async Task Init()
    {
        if (Database is not null)
            return;
        Database = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);
        await Database.CreateTableAsync<TaskItem>();
    }

    // Получить все задачи
    public async Task<List<TaskItem>> GetTasksAsync()
    {
        try
        {
            await Init();
            return await Database.Table<TaskItem>().ToListAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при загрузке задач: {ex.Message}");
            return new List<TaskItem>();
        }
    }

    // Сохранить новую или обновить существующую задачу
    public async Task<int> SaveTaskAsync(TaskItem item)
    {
        try
        {
            await Init();
            if (item.Id != 0)
                return await Database.UpdateAsync(item);
            else
                return await Database.InsertAsync(item);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при сохранении задачи: {ex.Message}");
            return -1;
        }
    }

    // Удалить задачу
    public async Task<int> DeleteTaskAsync(TaskItem item)
    {
        try
        {
            await Init();
            return await Database.DeleteAsync(item);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при удалении задачи: {ex.Message}");
            return -1;
        }
    }

    // Очистить все задачи
    public async Task<int> DeleteAllTasksAsync()
    {
        try
        {
            await Init();
            return await Database.DeleteAllAsync<TaskItem>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при очистке базы: {ex.Message}");
            return -1;
        }
    }
}
