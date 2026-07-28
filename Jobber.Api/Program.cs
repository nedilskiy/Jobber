var builder = WebApplication.CreateBuilder(args);

// 1. Добавляем сервисы в контейнер зависимостей (DI)
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// 2. Настраиваем конвейер обработки HTTP-запросов (Middleware)
if (app.Environment.IsDevelopment())
{
    
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Маппинг маршрутов для контроллеров
app.MapControllers();

app.Run();
