namespace ListaTarefas_CSharp_MVC_MVP_MVVM.Models;

public class TaskItem
{
    public int Id { get; set; }
    public string Description { get; set; }

    public TaskItem(int id, string description)
    {
        Id = id;
        Description = description;
    }
}
