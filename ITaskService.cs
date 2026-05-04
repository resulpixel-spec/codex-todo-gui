namespace TodoApp;

public interface ITaskService
{
    IReadOnlyList<TodoTask> GetAll();
    TodoTask Add(string text);
    void SetDone(int id, bool isDone);
    void Edit(int id, string newText);
    void Delete(int id);
}
