namespace ApiTareas2.Models.ML;

/// <summary>
/// Predicción de sentimiento del modelo ML.NET
/// </summary>
public class SentimentPrediction
{
    /// <summary>
    /// Texto analizado
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Sentimiento predicho (0 = Negativo, 1 = Positivo)
    /// </summary>
    public bool Prediction { get; set; }

    /// <summary>
    /// Probabilidad de la predicción
    /// </summary>
    public float Probability { get; set; }
}

/// <summary>
/// Request DTO para análisis de sentimiento
/// </summary>
public class SentimentRequest
{
    /// <summary>
    /// Texto a analizar
    /// </summary>
    public string Texto { get; set; } = string.Empty;
}

/// <summary>
/// Response DTO para análisis de sentimiento
/// </summary>
public class SentimentResponse
{
    /// <summary>
    /// Texto analizado
    /// </summary>
    public string Texto { get; set; } = string.Empty;

    /// <summary>
    /// Tipo de sentimiento detectado
    /// </summary>
    public string Sentimiento { get; set; } = string.Empty;

    /// <summary>
    /// Confianza de la predicción (0-100)
    /// </summary>
    public double Confianza { get; set; }

    /// <summary>
    /// Descripción del sentimiento
    /// </summary>
    public string Descripcion { get; set; } = string.Empty;
}
