namespace ApiTareas2.Models.ML;

/// <summary>
/// Modelo de datos para el análisis de sentimiento
/// </summary>
public class SentimentData
{
    /// <summary>
    /// Texto a analizar
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Etiqueta de sentimiento (0 = Negativo, 1 = Positivo)
    /// </summary>
    public bool Label { get; set; }
}
