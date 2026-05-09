# Lista de Tarefas em C# usando MVC + MVP + MVVM

## Objetivo

Este projeto cria uma aplicação simples de Lista de Tarefas em C# Console usando conceitos das três arquiteturas:

- MVC
- MVP
- MVVM

## Funcionalidades

- Adicionar tarefa
- Listar tarefas
- Remover tarefa
- Sair da aplicação

## Estrutura do projeto

```txt
Program.cs
Models/
  TaskItem.cs
  TaskModel.cs
Views/
  TaskView.cs
ViewModels/
  TaskViewModel.cs
Presenters/
  TaskPresenter.cs
Controllers/
  TaskController.cs
```

## Como rodar

Entre na pasta do projeto e execute:

```bash
dotnet run
```

## Explicação das camadas

### Model

Guarda os dados da aplicação.

Arquivos:

```txt
TaskItem.cs
TaskModel.cs
```

### View

Mostra informações na tela e lê dados digitados pelo usuário.

Arquivo:

```txt
TaskView.cs
```

### Controller

Recebe a opção escolhida no menu e chama o Presenter.

Arquivo:

```txt
TaskController.cs
```

### Presenter

Contém a lógica da aplicação, valida dados e chama o ViewModel.

Arquivo:

```txt
TaskPresenter.cs
```

### ViewModel

Faz a ponte entre Presenter e Model, mantendo o estado da lista de tarefas.

Arquivo:

```txt
TaskViewModel.cs
```

## Resumo para apresentação

A aplicação desenvolvida foi uma Lista de Tarefas em C# Console. Ela permite adicionar, listar e remover tarefas. O projeto aplica conceitos das três arquiteturas: MVC, MVP e MVVM. O Model armazena os dados, a View exibe a interface, o Controller controla o fluxo, o Presenter contém a lógica da aplicação e o ViewModel mantém o estado da tela.
