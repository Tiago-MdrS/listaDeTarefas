namespace ListaTarefas_.Models;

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
