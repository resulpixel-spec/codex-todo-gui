using System.Text.Json;

namespace TodoApp;

public class JsonTaskRepository : ITaskRepository
{
    private const string FilePath = "tasks.json";

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
    };

    public List<TodoTask> Load()
    {
        if (!File.Exists(FilePath))
            return new();

        try
        {
            var json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<List<TodoTask>>(json, Options) ?? new();
        }
        catch
        {
            return new();
        }
    }

    public void Save(IEnumerable<TodoTask> tasks)
    {
        var json = JsonSerializer.Serialize(tasks, Options);
        File.WriteAllText(FilePath, json);
    }
}
