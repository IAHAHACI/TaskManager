using TaskManager.Core.Models;
using System.Text.Json;

namespace TaskManager.Core.Storage;

public class TaskStorage
{
    private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "tasks.json");

    public bool SaveTaskListToFile(List<TaskItem> taskList)
    {
        string jsonString = JsonSerializer.Serialize(taskList);
        File.WriteAllText(_filePath, jsonString);
        return true;
    }

    public List<TaskItem>? LoadTaskListFile()
    {
        if (!File.Exists(_filePath))
            return [];

        string jsonString = File.ReadAllText(_filePath);

        List<TaskItem> taskList = JsonSerializer.Deserialize<List<TaskItem>>(jsonString);

        return taskList;
    }
}
