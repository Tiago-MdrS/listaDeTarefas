using ListaTarefas_CSharp_MVC_MVP_MVVM.Controllers;
using ListaTarefas_CSharp_MVC_MVP_MVVM.Models;
using ListaTarefas_CSharp_MVC_MVP_MVVM.Presenters;
using ListaTarefas_CSharp_MVC_MVP_MVVM.ViewModels;
using ListaTarefas_CSharp_MVC_MVP_MVVM.Views;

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
