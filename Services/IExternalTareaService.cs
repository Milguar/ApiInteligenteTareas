using ApiTareas2.Models;

namespace ApiTareas2.Services;

/// <summary>
/// Interfaz para el servicio de tareas externas
/// </summary>
public interface IExternalTareaService
{
    /// <summary>
    /// Obtiene todas las tareas externas
    /// </summary>
    Task<IEnumerable<TareaExternaDto>> GetAllTareasAsync();

    /// <summary>
    /// Obtiene una tarea externa por ID
    /// </summary>
    Task<TareaExternaDto?> GetTareaByIdAsync(int id);
}
