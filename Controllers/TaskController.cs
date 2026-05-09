using ListaTarefas_CSharp_MVC_MVP_MVVM.Presenters;
using ListaTarefas_CSharp_MVC_MVP_MVVM.Views;

namespace ListaTarefas_CSharp_MVC_MVP_MVVM.Controllers;

// ============================================================
// CONTROLLER
// Responsável por controlar o fluxo da aplicação.
// Ele recebe a opção escolhida pelo usuário e chama o Presenter.
// ============================================================

public class TaskController
{
    private readonly TaskView _view;
    private readonly TaskPresenter _presenter;

    public TaskController(TaskView view, TaskPresenter presenter)
    {
        _view = view;
        _presenter = presenter;
    }

    public void Start()
    {
        bool running = true;

        while (running)
        {
            _view.ShowMenu();
            string option = Console.ReadLine() ?? string.Empty;

            switch (option)
            {
                case "1":
                    _presenter.AddTask();
                    break;

                case "2":
                    _presenter.ListTasks();
                    break;

                case "3":
                    _presenter.RemoveTask();
                    break;

                case "0":
                    running = false;
                    break;

                default:
                    _view.ShowMessage("Opção inválida.");
                    break;
            }
        }

        Console.Clear();
        Console.WriteLine("Aplicação encerrada.");
    }
}
