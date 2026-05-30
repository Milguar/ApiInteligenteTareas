using ApiTareas2.Models.ML;
using ApiTareas2.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiTareas2.Controllers;

/// <summary>
/// Controlador para operaciones de Machine Learning
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class MlController : ControllerBase
{
    private readonly ISentimentService _sentimentService;
    private readonly ILogger<MlController> _logger;

    public MlController(ISentimentService sentimentService, ILogger<MlController> logger)
    {
        _sentimentService = sentimentService;
        _logger = logger;
    }

    /// <summary>
    /// Analiza el sentimiento de un texto
    /// </summary>
    /// <param name="request">Objeto con el texto a analizar</param>
    /// <returns>Predicción de sentimiento</returns>
    [HttpPost("sentimiento")]
    public async Task<ActionResult<SentimentResponse>> AnalyzeSentiment([FromBody] SentimentRequest request)
    {
        try
        {
            // Validar entrada
            if (request == null)
            {
                return BadRequest(new { message = "El request no puede ser nulo" });
            }

            if (string.IsNullOrWhiteSpace(request.Texto))
            {
                return BadRequest(new { message = "El texto no puede estar vacío" });
            }

            if (request.Texto.Length > 500)
            {
                return BadRequest(new { message = "El texto no puede exceder 500 caracteres" });
            }

            _logger.LogInformation("Analizando sentimiento para texto");

            var resultado = await _sentimentService.PredictSentimentAsync(request.Texto);

            return Ok(resultado);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Argumento inválido en análisis de sentimiento");
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Error de estado en análisis de sentimiento");
            return StatusCode(503, new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al analizar sentimiento");
            return StatusCode(500, new { message = "Error al analizar el sentimiento", error = ex.Message });
        }
    }
}
