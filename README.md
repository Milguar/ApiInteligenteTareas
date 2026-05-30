# API Tareas 2

API RESTful para la gestión de tareas desarrollada con ASP.NET Core 8, Entity Framework Core y SQLite.

## 🚀 Características

- **CRUD Completo**: Crear, leer, actualizar y eliminar tareas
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

## 📦 Estructura del Proyecto

```
ApiTareas2/
├── Controllers/
│   └── TareasController.cs      # Controlador REST
├── Data/
│   └── AppDbContext.cs          # DbContext de EF Core
├── Models/
│   ├── Tarea.cs                 # Entidad principal
│   ├── EstadoEnum.cs            # Enumeración de estados
│   └── PrioridadEnum.cs         # Enumeración de prioridades
├── Program.cs                    # Configuración de la aplicación
├── appsettings.json             # Configuración
└── ApiTareas2.csproj            # Archivo del proyecto
```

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
