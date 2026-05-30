using System.ComponentModel.DataAnnotations;

namespace ApiTareas2.Models;

public class Tarea
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El título es requerido")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "El título debe tener entre 1 y 200 caracteres")]
    public string Titulo { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    [Required(ErrorMessage = "El estado es requerido")]
    public EstadoTarea Estado { get; set; } = EstadoTarea.Pendiente;

    [Required(ErrorMessage = "La prioridad es requerida")]
    public PrioridadTarea Prioridad { get; set; } = PrioridadTarea.Media;

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    [Required(ErrorMessage = "La fecha de vencimiento es requerida")]
    public DateTime FechaVencimiento { get; set; }
}
