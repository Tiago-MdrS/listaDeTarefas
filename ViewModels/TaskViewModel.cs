using ListaTarefas_CSharp_MVC_MVP_MVVM.Models;

namespace ListaTarefas_CSharp_MVC_MVP_MVVM.ViewModels;


public class TaskViewModel
{
    private readonly TaskModel _model;

    public TaskViewModel(TaskModel model)
    {
        _model = model;
    }

    public List<TaskItem> Tasks => _model.GetTasks();

    public void AddTask(string description)
    {
        _model.AddTask(description);
    }

    public bool RemoveTask(int id)
    {
        return _model.RemoveTask(id);
    }
}
