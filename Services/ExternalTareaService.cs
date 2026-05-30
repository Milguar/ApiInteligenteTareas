using ApiTareas2.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace ApiTareas2.Services;

/// <summary>
/// Servicio para consumir la API externa de JSONPlaceholder
/// </summary>
public class ExternalTareaService : IExternalTareaService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ExternalTareaService> _logger;
    private const string BaseUrl = "https://jsonplaceholder.typicode.com";

    public ExternalTareaService(HttpClient httpClient, ILogger<ExternalTareaService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _httpClient.BaseAddress = new Uri(BaseUrl);
    }

    /// <summary>
    /// Obtiene todas las tareas externas
    /// </summary>
    public async Task<IEnumerable<TareaExternaDto>> GetAllTareasAsync()
    {
        try
        {
            _logger.LogInformation("Obteniendo todas las tareas externas de JSONPlaceholder");
            
            var tareas = await _httpClient.GetFromJsonAsync<List<TareaExternaDto>>("/todos");
            
            if (tareas == null)
            {
                _logger.LogWarning("No se obtuvieron tareas de la API externa");
                return new List<TareaExternaDto>();
            }

            _logger.LogInformation($"Se obtuvieron {tareas.Count} tareas externas exitosamente");
            return tareas;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error de conexión al obtener tareas externas de JSONPlaceholder");
            throw new Exception("Error al conectarse con la API externa", ex);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Error al deserializar las tareas externas");
            throw new Exception("Error al procesar los datos de la API externa", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inesperado al obtener tareas externas");
            throw new Exception("Error inesperado al obtener tareas externas", ex);
        }
    }

    /// <summary>
    /// Obtiene una tarea externa por ID
    /// </summary>
    public async Task<TareaExternaDto?> GetTareaByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation($"Obteniendo tarea externa con ID {id} de JSONPlaceholder");

            var tarea = await _httpClient.GetFromJsonAsync<TareaExternaDto>($"/todos/{id}");

            if (tarea == null)
            {
                _logger.LogWarning($"Tarea externa con ID {id} no encontrada");
                return null;
            }

            _logger.LogInformation($"Tarea externa con ID {id} obtenida exitosamente");
            return tarea;
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            _logger.LogWarning($"Tarea externa con ID {id} no encontrada en JSONPlaceholder");
            return null;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, $"Error de conexión al obtener tarea externa con ID {id}");
            throw new Exception("Error al conectarse con la API externa", ex);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, $"Error al deserializar la tarea externa con ID {id}");
            throw new Exception("Error al procesar los datos de la API externa", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error inesperado al obtener tarea externa con ID {id}");
            throw new Exception("Error inesperado al obtener tarea externa", ex);
        }
    }
}
