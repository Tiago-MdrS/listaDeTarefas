namespace ListaTarefas_CSharp_MVC_MVP_MVVM.Models;


public class TaskModel
{
    private readonly List<TaskItem> _tasks = new();
    private int _nextId = 1;

    public void AddTask(string description)
    {
        TaskItem task = new TaskItem(_nextId, description);
        _tasks.Add(task);
        _nextId++;
    }

    public bool RemoveTask(int id)
    {
        TaskItem? task = _tasks.FirstOrDefault(t => t.Id == id);

        if (task == null)
        {
            return false;
        }

        _tasks.Remove(task);
        return true;
    }

    public List<TaskItem> GetTasks()
    {
        return _tasks;
    }
}
