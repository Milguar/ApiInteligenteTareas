using ApiTareas2.Data;
using ApiTareas2.Models;
using ApiTareas2.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiTareas2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TareasController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<TareasController> _logger;
    private readonly IExternalTareaService _externalTareaService;

    public TareasController(
        AppDbContext context, 
        ILogger<TareasController> logger,
        IExternalTareaService externalTareaService)
    {
        _context = context;
        _logger = logger;
        _externalTareaService = externalTareaService;
    }

    /// <summary>
    /// Obtiene todas las tareas con filtros opcionales
    /// </summary>
    /// <param name="estado">Filtrar por estado (0=Pendiente, 1=EnProceso, 2=Completada)</param>
    /// <param name="prioridad">Filtrar por prioridad (0=Baja, 1=Media, 2=Alta)</param>
    /// <param name="fechaDesde">Filtrar tareas con fecha de vencimiento >= a esta fecha (yyyy-MM-dd)</param>
    /// <param name="fechaHasta">Filtrar tareas con fecha de vencimiento <= a esta fecha (yyyy-MM-dd)</param>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Tarea>>> GetTareas(
        [FromQuery] EstadoTarea? estado = null,
        [FromQuery] PrioridadTarea? prioridad = null,
        [FromQuery] DateTime? fechaDesde = null,
        [FromQuery] DateTime? fechaHasta = null)
    {
        try
        {
            var query = _context.Tareas.AsQueryable();

            // Filtro por estado
            if (estado.HasValue)
            {
                query = query.Where(t => t.Estado == estado.Value);
            }

            // Filtro por prioridad
            if (prioridad.HasValue)
            {
                query = query.Where(t => t.Prioridad == prioridad.Value);
            }

            // Filtro por rango de fechas de vencimiento
            if (fechaDesde.HasValue)
            {
                query = query.Where(t => t.FechaVencimiento.Date >= fechaDesde.Value.Date);
            }

            if (fechaHasta.HasValue)
            {
                query = query.Where(t => t.FechaVencimiento.Date <= fechaHasta.Value.Date);
            }

            var tareas = await query.OrderByDescending(t => t.FechaVencimiento).ToListAsync();
            return Ok(tareas);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener las tareas");
            return StatusCode(500, new { message = "Error al obtener las tareas" });
        }
    }

    /// <summary>
    /// Obtiene una tarea por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Tarea>> GetTarea(int id)
    {
        try
        {
            var tarea = await _context.Tareas.FindAsync(id);

            if (tarea == null)
            {
                return NotFound(new { message = "Tarea no encontrada" });
            }

            return Ok(tarea);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener la tarea con ID {Id}", id);
            return StatusCode(500, new { message = "Error al obtener la tarea" });
        }
    }

    /// <summary>
    /// Crea una nueva tarea
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Tarea>> CreateTarea(Tarea tarea)
    {
        try
        {
            // Validar que el título no esté vacío
            if (string.IsNullOrWhiteSpace(tarea.Titulo))
            {
                return BadRequest(new { message = "El título es requerido" });
            }

            // Validar que la fecha de vencimiento no sea menor a hoy
            if (tarea.FechaVencimiento.Date < DateTime.UtcNow.Date)
            {
                return BadRequest(new { message = "La fecha de vencimiento no puede ser menor a hoy" });
            }

            // Validar que el estado sea válido
            if (!Enum.IsDefined(typeof(EstadoTarea), tarea.Estado))
            {
                return BadRequest(new { message = "Estado inválido" });
            }

            // Validar que la prioridad sea válida
            if (!Enum.IsDefined(typeof(PrioridadTarea), tarea.Prioridad))
            {
                return BadRequest(new { message = "Prioridad inválida" });
            }

            tarea.FechaCreacion = DateTime.UtcNow;
            _context.Tareas.Add(tarea);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTarea), new { id = tarea.Id }, tarea);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear la tarea");
            return StatusCode(500, new { message = "Error al crear la tarea" });
        }
    }

    /// <summary>
    /// Actualiza una tarea existente
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTarea(int id, Tarea tarea)
    {
        try
        {
            // Validar que la ID coincida
            if (id != tarea.Id)
            {
                return BadRequest(new { message = "La ID de la tarea no coincide" });
            }

            // Validar que el título no esté vacío
            if (string.IsNullOrWhiteSpace(tarea.Titulo))
            {
                return BadRequest(new { message = "El título es requerido" });
            }

            // Validar que la fecha de vencimiento no sea menor a hoy
            if (tarea.FechaVencimiento.Date < DateTime.UtcNow.Date)
            {
                return BadRequest(new { message = "La fecha de vencimiento no puede ser menor a hoy" });
            }

            // Validar que el estado sea válido
            if (!Enum.IsDefined(typeof(EstadoTarea), tarea.Estado))
            {
                return BadRequest(new { message = "Estado inválido" });
            }

            // Validar que la prioridad sea válida
            if (!Enum.IsDefined(typeof(PrioridadTarea), tarea.Prioridad))
            {
                return BadRequest(new { message = "Prioridad inválida" });
            }

            var tareaExistente = await _context.Tareas.FindAsync(id);
            if (tareaExistente == null)
            {
                return NotFound(new { message = "Tarea no encontrada" });
            }

            // Preservar la fecha de creación
            tarea.FechaCreacion = tareaExistente.FechaCreacion;

            _context.Entry(tareaExistente).CurrentValues.SetValues(tarea);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Tarea actualizada correctamente", tarea = tareaExistente });
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogError(ex, "Error de concurrencia al actualizar la tarea");
            return StatusCode(500, new { message = "Error de concurrencia al actualizar la tarea" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar la tarea");
            return StatusCode(500, new { message = "Error al actualizar la tarea" });
        }
    }

    /// <summary>
    /// Elimina una tarea por ID
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTarea(int id)
    {
        try
        {
            var tarea = await _context.Tareas.FindAsync(id);
            if (tarea == null)
            {
                return NotFound(new { message = "Tarea no encontrada" });
            }

            _context.Tareas.Remove(tarea);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Tarea eliminada correctamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar la tarea con ID {Id}", id);
            return StatusCode(500, new { message = "Error al eliminar la tarea" });
        }
    }

    /// <summary>
    /// Obtiene todas las tareas externas de JSONPlaceholder
    /// </summary>
    [HttpGet("externas")]
    public async Task<ActionResult<IEnumerable<TareaExternaDto>>> GetTareasExternas()
    {
        try
        {
            var tareas = await _externalTareaService.GetAllTareasAsync();
            return Ok(tareas);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener tareas externas");
            return StatusCode(503, new { message = "Error al obtener tareas de la API externa", error = ex.Message });
        }
    }

    /// <summary>
    /// Obtiene una tarea externa por ID de JSONPlaceholder
    /// </summary>
    [HttpGet("externas/{id}")]
    public async Task<ActionResult<TareaExternaDto>> GetTareaExterna(int id)
    {
        try
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "El ID debe ser mayor a 0" });
            }

            var tarea = await _externalTareaService.GetTareaByIdAsync(id);

            if (tarea == null)
            {
                return NotFound(new { message = "Tarea externa no encontrada" });
            }

            return Ok(tarea);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error al obtener tarea externa con ID {id}");
            return StatusCode(503, new { message = "Error al obtener la tarea de la API externa", error = ex.Message });
        }
    }
}
