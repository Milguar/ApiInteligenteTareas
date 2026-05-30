using ApiTareas2.Models.ML;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace ApiTareas2.Services;

/// <summary>
/// Interfaz para el servicio de análisis de sentimiento
/// </summary>
public interface ISentimentService
{
    /// <summary>
    /// Predice el sentimiento de un texto
    /// </summary>
    Task<SentimentResponse> PredictSentimentAsync(string texto);

    /// <summary>
    /// Entrena el modelo (llamar una sola vez en la inicialización)
    /// </summary>
    Task TrainModelAsync();
}

/// <summary>
/// Servicio de análisis de sentimiento usando ML.NET
/// </summary>
public class SentimentService : ISentimentService
{
    private readonly ILogger<SentimentService> _logger;
    private readonly MLContext _mlContext;
    private ITransformer? _model;
    private PredictionEngine<SentimentData, SentimentPrediction>? _predictionEngine;
    private const string ModelPath = "sentiment_model.zip";
    private const string DatasetPath = "Data/sentimentdata.csv";

    public SentimentService(ILogger<SentimentService> logger)
    {
        _logger = logger;
        _mlContext = new MLContext();
    }

    /// <summary>
    /// Entrena el modelo de sentimiento
    /// </summary>
    public async Task TrainModelAsync()
    {
        try
        {
            _logger.LogInformation("Iniciando entrenamiento del modelo de sentimiento");

            // Verificar si el modelo ya existe
            if (File.Exists(ModelPath))
            {
                _logger.LogInformation("Modelo encontrado, cargando desde disco");
                _model = _mlContext.Model.Load(ModelPath, out var inputSchema);
                _predictionEngine = _mlContext.Model.CreatePredictionEngine<SentimentData, SentimentPrediction>(_model);
                return;
            }

            // Cargar datos
            _logger.LogInformation($"Cargando datos desde {DatasetPath}");
            IDataView dataView = _mlContext.Data.LoadFromTextFile<SentimentData>(
                path: DatasetPath,
                hasHeader: true,
                separatorChar: ',');

            // Dividir datos en entrenamiento y prueba (80-20)
            var dataSplit = _mlContext.Data.TrainTestSplit(dataView, testFraction: 0.2);

            // Pipeline de procesamiento
            _logger.LogInformation("Construyendo pipeline de ML");
            var pipeline = _mlContext.Transforms.Text.FeaturizeText(
                outputColumnName: "Features",
                inputColumnName: nameof(SentimentData.Text))
                .Append(_mlContext.BinaryClassification.Trainers.SdcaLogisticRegression(
                    labelColumnName: nameof(SentimentData.Label),
                    featureColumnName: "Features"));

            // Entrenar modelo
            _logger.LogInformation("Entrenando modelo");
            _model = pipeline.Fit(dataSplit.TrainSet);

            // Evaluar modelo
            var predictions = _model.Transform(dataSplit.TestSet);
            var metrics = _mlContext.BinaryClassification.Evaluate(
                data: predictions,
                labelColumnName: nameof(SentimentData.Label),
                scoreColumnName: "Score");

            _logger.LogInformation($"Modelo entrenado exitosamente");
            _logger.LogInformation($"Precisión: {metrics.Accuracy:P}");
            _logger.LogInformation($"AUC: {metrics.AreaUnderRocCurve:P}");

            // Guardar modelo
            _logger.LogInformation($"Guardando modelo en {ModelPath}");
            _mlContext.Model.Save(_model, dataView.Schema, ModelPath);

            // Crear engine de predicción
            _predictionEngine = _mlContext.Model.CreatePredictionEngine<SentimentData, SentimentPrediction>(_model);

            _logger.LogInformation("Entrenamiento completado exitosamente");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error durante el entrenamiento del modelo");
            throw;
        }
    }

    /// <summary>
    /// Predice el sentimiento de un texto
    /// </summary>
    public async Task<SentimentResponse> PredictSentimentAsync(string texto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                throw new ArgumentException("El texto no puede estar vacío");
            }

            if (_predictionEngine == null)
            {
                throw new InvalidOperationException("El modelo no ha sido entrenado");
            }

            _logger.LogInformation("Prediciendo sentimiento para texto");

            var sampleData = new SentimentData { Text = texto };
            var prediction = _predictionEngine.Predict(sampleData);

            var confianza = (double)prediction.Probability * 100;
            var sentimiento = prediction.Prediction ? "Positivo" : "Negativo";
            var descripcion = prediction.Prediction
                ? $"El análisis detecta sentimiento positivo con {confianza:F2}% de confianza"
                : $"El análisis detecta sentimiento negativo con {confianza:F2}% de confianza";

            return new SentimentResponse
            {
                Texto = texto,
                Sentimiento = sentimiento,
                Confianza = confianza,
                Descripcion = descripcion
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al predecir sentimiento");
            throw;
        }
    }
}
