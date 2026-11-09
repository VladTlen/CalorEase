using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Services;
using Infrastucture.Data;
using Infrastucture.Mail;
using Infrastucture.Repositories;
using Infrastucture.SeedData;
using Mail.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Products;
using Receipts.Parsers;

var builder = WebApplication.CreateBuilder(args);

// 1. Настройка логирования (можно добавить Serilog позже)
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// 2. Настройка конфигурации (почта)
var gmailAppPassword = Environment.GetEnvironmentVariable("GMAIL_APP_PASSWORD");
if (!string.IsNullOrWhiteSpace(gmailAppPassword))
{
	builder.Configuration["Email:AppPassword"] = gmailAppPassword;
}
builder.Services.Configure<EmailConfiguration>(builder.Configuration.GetSection("Email"));
builder.Services.AddSingleton(sp => sp.GetRequiredService<IOptions<EmailConfiguration>>().Value);

// 3. DbContext (PostgreSQL)
var connectionString = Environment.GetEnvironmentVariable("POSTGRES_CONNECTION_STRING")
	?? builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<CalorEaseDbContext>(options =>
	options.UseNpgsql(connectionString));

// 4. Регистрация репозиториев
builder.Services.AddScoped<IMessageRepository, MessageRepository>();
builder.Services.AddScoped<IReceiptRepository, ReceiptRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();

// 5. Регистрация сервисов приложения
builder.Services.AddScoped<IProcessingService, ReceiptProcessingService>();
builder.Services.AddScoped<IEmailReceiver, ImapMessageFetcher>();
builder.Services.AddScoped<IProductMatcher, ProductMatcher>();
//builder.Services.AddScoped<IProductCache, ProductCache>();
builder.Services.AddSingleton<CalorEase.SyncState>();
builder.Services.AddHostedService<CalorEase.EmailFetchWorker>();

// 6. Парсеры и резолвер
builder.Services.AddScoped<IReceiptParser, PyaterochkaParser>();
builder.Services.AddScoped<IReceiptParser, KonturParser>();
builder.Services.AddScoped<IReceiptParser, LifeMartParser>();
builder.Services.AddScoped<IReceiptParserResolver, ReceiptParserResolver>();

// 7. Нормализатор (без состояния — singleton)
builder.Services.AddSingleton<IProductNameNormalizer, ProductNameNormalizer>();

// 8. Добавление контроллеров
builder.Services.AddControllers();

// 9. Swagger (опционально)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
	var db = scope.ServiceProvider.GetRequiredService<CalorEaseDbContext>();
	var logger = scope.ServiceProvider.GetRequiredService<ILogger<DatabaseSeeder>>();
	await DatabaseSeeder.SeedAsync(db, logger);
}

// 10. Использование Swagger в разработке
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
