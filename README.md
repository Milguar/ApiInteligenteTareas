# API Tareas 2

API RESTful para la gestión de tareas desarrollada con ASP.NET Core 8, Entity Framework Core y SQLite.

## 🚀 Características

- **CRUD Completo**: Crear, leer, actualizar y eliminar tareas
- **Filtros avanzados**: Filtrar por estado, prioridad y rango de fechas
- **Consumo de APIs externas**: Integración con JSONPlaceholder
- **Machine Learning**: Análisis de sentimiento con ML.NET
- **Validaciones**: 
  - Título requerido
  - Estado y Prioridad validados
  - Fecha de vencimiento no menor a hoy
- **Base de datos**: SQLite con Entity Framework Core
- **Documentación API**: Swagger/OpenAPI
- **CORS habilitado**: Para consumo desde clientes web

## 📋 Requisitos

- .NET 8 SDK
- Visual Studio Code o Visual Studio 2022

## 🔧 Instalación

1. Restaurar dependencias:
```bash
dotnet restore
```

2. La base de datos SQLite se crea automáticamente al ejecutar la aplicación.

## ▶️ Ejecutar la aplicación

```bash
dotnet run
```

La API estará disponible en: `https://localhost:5001`

Swagger UI: `https://localhost:5001/` (en desarrollo)

## 📚 Entidad Tarea

```csharp
public class Tarea
{
    public int Id { get; set; }
    public string Titulo { get; set; }           // Requerido
    public string? Descripcion { get; set; }
    public EstadoTarea Estado { get; set; }       // Requerido
    public PrioridadTarea Prioridad { get; set; } // Requerido
    public DateTime FechaCreacion { get; set; }
    public DateTime FechaVencimiento { get; set; } // No menor a hoy
}
```

### Enumeraciones

**EstadoTarea:**
- Pendiente (0)
- EnProceso (1)
- Completada (2)

**PrioridadTarea:**
- Baja (0)
- Media (1)
- Alta (2)

## 🔌 Endpoints

### GET /api/tareas
Obtiene todas las tareas

**Respuesta:**
```json
[
  {
    "id": 1,
    "titulo": "Mi Primera Tarea",
    "descripcion": "Descripción de la tarea",
    "estado": 0,
    "prioridad": 1,
    "fechaCreacion": "2026-05-29T10:30:00Z",
    "fechaVencimiento": "2026-06-15T00:00:00Z"
  }
]
```

### GET /api/tareas/{id}
Obtiene una tarea por ID

**Parámetros:**
- `id` (int): ID de la tarea

### POST /api/tareas
Crea una nueva tarea

**Body:**
```json
{
  "titulo": "Nueva Tarea",
  "descripcion": "Descripción",
  "estado": 0,
  "prioridad": 1,
  "fechaVencimiento": "2026-06-15T00:00:00Z"
}
```

### PUT /api/tareas/{id}
Actualiza una tarea existente

**Parámetros:**
- `id` (int): ID de la tarea

**Body:**
```json
{
  "id": 1,
  "titulo": "Tarea Actualizada",
  "descripcion": "Nueva descripción",
  "estado": 1,
  "prioridad": 2,
  "fechaCreacion": "2026-05-29T10:30:00Z",
  "fechaVencimiento": "2026-06-20T00:00:00Z"
}
```

### DELETE /api/tareas/{id}
Elimina una tarea

**Parámetros:**
- `id` (int): ID de la tarea

## 🤖 Análisis de Sentimiento (ML.NET)

### POST /api/ml/sentimiento
Analiza el sentimiento de un texto usando un modelo entrenado con ML.NET

**Request:**
```json
{
  "texto": "Este producto es excelente y de muy buena calidad"
}
```

**Response (Positivo):**
```json
{
  "texto": "Este producto es excelente y de muy buena calidad",
  "sentimiento": "Positivo",
  "confianza": 95.32,
  "descripcion": "El análisis detecta sentimiento positivo con 95.32% de confianza"
}
```

**Response (Negativo):**
```json
{
  "texto": "Horrible servicio muy decepcionado",
  "sentimiento": "Negativo",
  "confianza": 87.45,
  "descripcion": "El análisis detecta sentimiento negativo con 87.45% de confianza"
}
```

**Validaciones:**
- Texto requerido (no vacío)
- Máximo 500 caracteres

**Códigos de respuesta:**
- `200`: Análisis exitoso
- `400`: Texto inválido
- `500`: Error interno
- `503`: Modelo no disponible

## 📦 Estructura del Proyecto

```
ApiTareas2/
├── Controllers/
│   ├── TareasController.cs      # Controlador REST (Tareas)
│   └── MlController.cs          # Controlador de Machine Learning
├── Data/
│   ├── AppDbContext.cs          # DbContext de EF Core
│   └── sentimentdata.csv        # Dataset para entrenamiento
├── Models/
│   ├── Tarea.cs                 # Entidad principal
│   ├── EstadoEnum.cs            # Enumeración de estados
│   ├── PrioridadEnum.cs         # Enumeración de prioridades
│   ├── TareaExternaDto.cs       # DTO de tareas externas
│   └── ML/
│       ├── SentimentData.cs     # Modelo de datos para ML
│       └── SentimentDtos.cs     # DTOs de sentimiento
├── Services/
│   ├── ExternalTareaService.cs  # Servicio de tareas externas
│   └── SentimentService.cs      # Servicio de análisis de sentimiento
├── Program.cs                    # Configuración de la aplicación
├── appsettings.json             # Configuración
└── ApiTareas2.csproj            # Archivo del proyecto
```

## 🤖 ML.NET - Análisis de Sentimiento

El servicio incluye un modelo entrenado con ML.NET para análisis de sentimiento:

### Características:
- **Algoritmo**: Regresión logística SDCA
- **Dataset**: 20 ejemplos de entrenamiento en `Data/sentimentdata.csv`
- **Modelo almacenado**: `sentiment_model.zip` (se genera automáticamente)
- **Precisión**: Entrenamiento en tiempo de inicio de la aplicación

### Cómo funciona:
1. Al iniciar la aplicación, se entrena automáticamente el modelo
2. Si el modelo ya existe, se carga desde disco
3. El modelo realiza predicciones en tiempo real
4. Devuelve confianza (0-100%) junto con la predicción

### Mejorar el modelo:
Para mejorar la precisión:
1. Agregar más ejemplos al archivo `Data/sentimentdata.csv`
2. Usar datos más variados y balanceados
3. Implementar validación cruzada
4. Ajustar los hiperparámetros del trainer

## 🔍 Validaciones

- **Título**: Requerido, máximo 200 caracteres
- **Estado**: Debe ser Pendiente, EnProceso o Completada
- **Prioridad**: Debe ser Baja, Media o Alta
- **Fecha de Vencimiento**: No puede ser menor a la fecha actual
- **Descripción**: Máximo 2000 caracteres (opcional)

## 🚀 Próximos Pasos

1. Crear migraciones de EF Core (si es necesario):
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

2. Agregar autenticación/autorización
3. Implementar filtros avanzados
4. Agregar logging persistente
5. Crear tests unitarios

## 📝 Licencia

Este proyecto es de código abierto.
