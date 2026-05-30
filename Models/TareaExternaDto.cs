namespace ApiTareas2.Models;

/// <summary>
/// DTO para las tareas externas de JSONPlaceholder
/// </summary>
public class TareaExternaDto
{
    public int UserId { get; set; }
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool Completed { get; set; }
}
