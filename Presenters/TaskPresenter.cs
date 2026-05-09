using ListaTarefas_CSharp_MVC_MVP_MVVM.ViewModels;
using ListaTarefas_CSharp_MVC_MVP_MVVM.Views;

namespace ListaTarefas_CSharp_MVC_MVP_MVVM.Presenters;

public class TaskPresenter
{
    private readonly TaskView _view;
    private readonly TaskViewModel _viewModel;

    public TaskPresenter(TaskView view, TaskViewModel viewModel)
    {
        _view = view;
        _viewModel = viewModel;
    }

    public void AddTask()
    {
        string description = _view.ReadTaskDescription();

        if (string.IsNullOrWhiteSpace(description))
        {
            _view.ShowMessage("Erro: a descrição da tarefa não pode estar vazia.");
            return;
        }

        _viewModel.AddTask(description);
        _view.ShowMessage("Tarefa adicionada com sucesso!");
    }

    public void ListTasks()
    {
        _view.ShowTasks(_viewModel.Tasks);
    }

    public void RemoveTask()
    {
        int id = _view.ReadTaskId();

        if (id <= 0)
        {
            _view.ShowMessage("Erro: ID inválido.");
            return;
        }

        bool removed = _viewModel.RemoveTask(id);

        if (removed)
        {
            _view.ShowMessage("Tarefa removida com sucesso!");
        }
        else
        {
            _view.ShowMessage("Erro: tarefa não encontrada.");
        }
    }
}
