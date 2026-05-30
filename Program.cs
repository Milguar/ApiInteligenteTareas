using ApiTareas2.Data;
using ApiTareas2.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configuración de servicios
builder.Services.AddControllers();

// Configuración de Entity Framework Core con SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=ApiTareas2.db"));

// Configuración de HttpClient para consumir APIs externas
builder.Services.AddHttpClient<IExternalTareaService, ExternalTareaService>()
    .SetHandlerLifetime(TimeSpan.FromMinutes(5));

// Configuración del servicio de análisis de sentimiento
builder.Services.AddScoped<ISentimentService, SentimentService>();

// Configuración de Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "API Tareas",
        Version = "v1",
        Description = "API para la gestión de tareas con validaciones y persistencia en SQLite"
    });
});

// Configuración de CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Crear la base de datos si no existe
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();
}

// Entrenar el modelo de sentimiento
using (var scope = app.Services.CreateScope())
{
    var sentimentService = scope.ServiceProvider.GetRequiredService<ISentimentService>();
    await sentimentService.TrainModelAsync();
}

// Configuración del pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "API Tareas v1");
        options.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();

app.MapControllers();

app.Run();
