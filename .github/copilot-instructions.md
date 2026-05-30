# Instrucciones para el Proyecto ApiTareas2

## Descripción del Proyecto

ApiTareas2 es una API RESTful desarrollada con ASP.NET Core 8, Entity Framework Core y SQLite para la gestión de tareas con validaciones completas.

## Tecnologías

- **.NET 8**
- **ASP.NET Core Web API**
- **Entity Framework Core**
- **SQLite**
- **Swagger/OpenAPI**

## Configuración Completada

✅ Estructura de proyecto creada
✅ Modelos con enumeraciones (Estado y Prioridad)
✅ DbContext configurado para SQLite
✅ Controlador CRUD completo con validaciones
✅ Program.cs configurado con dependencias
✅ CORS habilitado
✅ Swagger integrado para documentación

## Cómo Ejecutar

```bash
dotnet restore
dotnet run
```

La API estará disponible en: `https://localhost:5001`

## Estructura

- **Models/**: Entidades (Tarea, EstadoEnum, PrioridadEnum)
- **Controllers/**: Controlador REST (TareasController)
- **Data/**: Contexto de base de datos (AppDbContext)
- **Program.cs**: Configuración principal

## Validaciones Implementadas

- Título requerido (máx. 200 caracteres)
- Estado requerido (Pendiente, EnProceso, Completada)
- Prioridad requerida (Baja, Media, Alta)
- Fecha de vencimiento >= fecha actual
- Descripción opcional (máx. 2000 caracteres)

## Endpoints Implementados

- `GET /api/tareas` - Obtener todas las tareas
- `GET /api/tareas/{id}` - Obtener tarea por ID
- `POST /api/tareas` - Crear nueva tarea
- `PUT /api/tareas/{id}` - Actualizar tarea
- `DELETE /api/tareas/{id}` - Eliminar tarea

## Base de Datos

La base de datos SQLite (ApiTareas2.db) se crea automáticamente al ejecutar la aplicación.

## Notas Importantes

1. El archivo de base de datos SQLite se generará automáticamente
2. La aplicación está configurada para HTTPS
3. CORS está habilitado para desarrollo (AllowAll)
4. Swagger está disponible en el root en modo Development
