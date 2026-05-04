namespace TodoApp;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;
    private readonly List<TodoTask> _tasks;

    public TaskService(ITaskRepository repository)
    {
        _repository = repository;
        _tasks = repository.Load();
    }

    public IReadOnlyList<TodoTask> GetAll() => _tasks.AsReadOnly();

    public TodoTask Add(string text)
    {
        var id = _tasks.Count > 0 ? _tasks.Max(t => t.Id) + 1 : 1;
        var task = new TodoTask { Id = id, Text = text, IsDone = false };
        _tasks.Add(task);
        _repository.Save(_tasks);
        return task;
    }

    public void SetDone(int id, bool isDone)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task is null) return;
        task.IsDone = isDone;
        _repository.Save(_tasks);
    }

    public void Edit(int id, string newText)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task is null) return;
        task.Text = newText;
        _repository.Save(_tasks);
    }

    public void Delete(int id)
    {
        _tasks.RemoveAll(t => t.Id == id);
        _repository.Save(_tasks);
    }
}
