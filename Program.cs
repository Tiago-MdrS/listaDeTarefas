using ListaTarefas_.Controllers;
using ListaTarefas_.Models;
using ListaTarefas_.Presenters;
using ListaTarefas_.ViewModels;
using ListaTarefas_.Views;

// APLICAÇÃO DE LISTA DE TAREFAS USANDO MVC + MVP + MVVM
// ============================================================
//
// A mesma aplicação utiliza conceitos das três arquiteturas:
//
// MVC:
// - Model: representa os dados
// - View: representa a tela
// - Controller: recebe comandos do usuário
//
// MVP:
// - Presenter: contém a lógica principal da aplicação
// - View: apenas exibe dados e recebe entrada
//
// MVVM:
// - ViewModel: guarda o estado da tela e notifica mudanças
//


TaskModel model = new TaskModel();
TaskViewModel viewModel = new TaskViewModel(model);
TaskView view = new TaskView();
TaskPresenter presenter = new TaskPresenter(view, viewModel);
TaskController controller = new TaskController(view, presenter);

controller.Start();
