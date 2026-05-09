using ListaTarefas_CSharp_MVC_MVP_MVVM.Models;

namespace ListaTarefas_CSharp_MVC_MVP_MVVM.Views;


public class TaskView
{
    public void ShowMenu()
    {
        Console.Clear();
        Console.WriteLine("======================================");
        Console.WriteLine(" LISTA DE TAREFAS - MVC + MVP + MVVM");
        Console.WriteLine("======================================");
        Console.WriteLine("1 - Adicionar tarefa");
        Console.WriteLine("2 - Listar tarefas");
        Console.WriteLine("3 - Remover tarefa");
        Console.WriteLine("0 - Sair");
        Console.WriteLine("======================================");
        Console.Write("Escolha uma opção: ");
    }

    public string ReadTaskDescription()
    {
        Console.Write("Digite a descrição da tarefa: ");
        return Console.ReadLine() ?? string.Empty;
    }

    public int ReadTaskId()
    {
        Console.Write("Digite o ID da tarefa: ");

        bool success = int.TryParse(Console.ReadLine(), out int id);

        if (!success)
        {
            return -1;
        }

        return id;
    }

    public void ShowTasks(List<TaskItem> tasks)
    {
        Console.Clear();
        Console.WriteLine("========== TAREFAS CADASTRADAS ==========");

        if (tasks.Count == 0)
        {
            Console.WriteLine("Nenhuma tarefa cadastrada.");
        }
        else
        {
            foreach (TaskItem task in tasks)
            {
                Console.WriteLine($"ID: {task.Id} | Tarefa: {task.Description}");
            }
        }

        Console.WriteLine("=========================================");
        Pause();
    }

    public void ShowMessage(string message)
    {
        Console.WriteLine();
        Console.WriteLine(message);
        Pause();
    }

    public void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Pressione ENTER para continuar...");
        Console.ReadLine();
    }
}
