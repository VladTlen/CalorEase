using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Services;
using CalorEase;
using Domain.Entities;
using Domain.Enums;
using Infrastucture.Data;
using Infrastucture.External;
using Infrastucture.Mail;
using Infrastucture.Repositories;
using Infrastucture.Security;
using Infrastucture.SeedData;
using Mail.Configuration;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Products;
using Receipts.Parsers;

CalorEase.EnvFileLoader.Load(Directory.GetCurrentDirectory(), AppContext.BaseDirectory);

var builder = WebApplication.CreateBuilder(args);

var gmailAddress = Environment.GetEnvironmentVariable("GMAIL_ADDRESS");
if (!string.IsNullOrWhiteSpace(gmailAddress))
    builder.Configuration["Email:Address"] = gmailAddress;
var gmailSenders = Environment.GetEnvironmentVariable("GMAIL_SENDERS");
if (!string.IsNullOrWhiteSpace(gmailSenders))
{
    var senderList = gmailSenders.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    for (var i = 0; i < senderList.Length; i++)
        builder.Configuration[$"Email:Senders:{i}"] = senderList[i];
}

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
builder.Services.AddScoped<IEmailAccountRepository, EmailAccountRepository>();
builder.Services.AddScoped<IProductCandidateRepository, ProductCandidateRepository>();

// 5. Регистрация сервисов приложения
builder.Services.AddScoped<IProcessingService, ReceiptProcessingService>();
builder.Services.AddScoped<IProductCandidateCollector, ProductCandidateCollector>();
builder.Services.AddScoped<IProductFiller, ProductFiller>();
builder.Services.AddSingleton<ProductLookupUsage>();
builder.Services.AddHttpClient<IProductLookup, OpenRouterTavilyProductLookup>(
	client => client.Timeout = TimeSpan.FromSeconds(90));
builder.Services.AddSingleton<IPasswordProtector, AesGcmPasswordProtector>();
builder.Services.AddSingleton<IEmailReceiverFactory, EmailReceiverFactory>();
builder.Services.AddHttpClient<IEmailAccessTokenProvider, GoogleEmailAccessTokenProvider>();
builder.Services.AddScoped<IProductMatcher, ProductMatcher>();
//builder.Services.AddScoped<IProductCache, ProductCache>();
builder.Services.AddSingleton<CalorEase.SyncState>();
builder.Services.AddHostedService<CalorEase.EmailFetchWorker>();
builder.Services.AddHostedService<CalorEase.ProductCandidateCollectorWorker>();
builder.Services.AddHostedService<CalorEase.ProductFillerWorker>();

// 6. Парсеры и резолвер
builder.Services.AddScoped<IReceiptParser, PyaterochkaParser>();
builder.Services.AddScoped<IReceiptParser, KonturParser>();
builder.Services.AddScoped<IReceiptParser, LifeMartParser>();
builder.Services.AddScoped<IReceiptParserResolver, ReceiptParserResolver>();

// 7. Нормализатор (без состояния — singleton)
builder.Services.AddSingleton<IProductNameNormalizer, ProductNameNormalizer>();
builder.Services.AddSingleton<IProductFoodFilter, ProductFoodFilter>();

// 8. Добавление контроллеров
builder.Services.AddControllers();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
	.AddCookie(options =>
	{
		options.Cookie.Name = "CalorEase.Auth";
		options.Cookie.SameSite = SameSiteMode.Lax;
		options.LoginPath = "/account";
		options.ExpireTimeSpan = TimeSpan.FromDays(30);
	});
builder.Services.AddAuthorization();
builder.Services.AddHttpClient<GoogleOAuthService>();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<CalorEase.Web.CurrentUserService>();
builder.Services.AddScoped<CalorEase.Web.DashboardService>();
builder.Services.AddScoped<CalorEase.Web.ReceiptsService>();
builder.Services.AddScoped<CalorEase.Web.SettingsService>();
builder.Services.AddScoped<CalorEase.Web.PriceAnalyticsService>();
builder.Services.AddScoped<CalorEase.Web.ProductCatalogService>();

// 9. Swagger (опционально)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
	var db = scope.ServiceProvider.GetRequiredService<CalorEaseDbContext>();
	var logger = scope.ServiceProvider.GetRequiredService<ILogger<DatabaseSeeder>>();
	await db.Database.MigrateAsync();
	await DatabaseSeeder.SeedAsync(db, logger);

	var emailConfig = scope.ServiceProvider.GetRequiredService<IOptions<EmailConfiguration>>().Value;
	if (!string.IsNullOrWhiteSpace(emailConfig.Address))
	{
		var owner = await db.Users.FirstOrDefaultAsync(x => x.TelegramChatId == 0);
		if (owner is null)
		{
			owner = new UserEntity
			{
				TelegramChatId = 0,
				DisplayName = "owner"
			};
			db.Users.Add(owner);
		}

		var account = await db.EmailAccounts
			.OrderBy(x => x.CreatedAt)
			.FirstOrDefaultAsync();

		if (account is null)
		{
			var passwordProtector = scope.ServiceProvider.GetRequiredService<IPasswordProtector>();
			account = new EmailAccountEntity
			{
				EmailAddress = emailConfig.Address.Trim().ToLowerInvariant(),
				OwnerUserId = owner.Id,
				ImapHost = builder.Configuration["Email:ImapHost"] ?? "imap.gmail.com",
				EncryptedPassword = passwordProtector.Protect(emailConfig.AppPassword),
				IsActive = true,
				LastFetchedAt = null
			};
			db.EmailAccounts.Add(account);
			db.UserEmailAccountAccess.Add(new UserEmailAccountAccessEntity
			{
				UserId = owner.Id,
				EmailAccountId = account.Id,
				Role = AccessRole.Owner
			});
			await db.SaveChangesAsync();
			logger.LogInformation("Создан bootstrap-ящик {EmailAddress} с owner {UserId}.", account.EmailAddress, owner.Id);
		}
		else if (string.IsNullOrWhiteSpace(account.EncryptedPassword)
			|| string.Equals(account.EmailAddress, "legacy@local", StringComparison.OrdinalIgnoreCase))
		{
			var passwordProtector = scope.ServiceProvider.GetRequiredService<IPasswordProtector>();
			account.EmailAddress = emailConfig.Address.Trim().ToLowerInvariant();
			account.ImapHost = builder.Configuration["Email:ImapHost"] ?? "imap.gmail.com";
			account.EncryptedPassword = passwordProtector.Protect(emailConfig.AppPassword);
			account.OwnerUserId = owner.Id;
			account.AuthType = EmailAuthType.AppPassword;

			var hasAccess = await db.UserEmailAccountAccess.AnyAsync(x =>
				x.UserId == owner.Id && x.EmailAccountId == account.Id);
			if (!hasAccess)
			{
				db.UserEmailAccountAccess.Add(new UserEmailAccountAccessEntity
				{
					UserId = owner.Id,
					EmailAccountId = account.Id,
					Role = AccessRole.Owner
				});
			}

			await db.SaveChangesAsync();
			logger.LogInformation("Bootstrap-ящик {EmailAddress} обновлён из конфигурации.", account.EmailAddress);
		}

		if (owner.GroupId is null)
		{
			var group = new GroupEntity
			{
				Name = "Моя группа"
			};
			db.Groups.Add(group);
			owner.GroupId = group.Id;
		}

		account.GroupId ??= owner.GroupId;
		await db.SaveChangesAsync();
	}
}

// 10. Использование Swagger в разработке
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAntiforgery();
app.UseAuthorization();
app.MapControllers();
app.MapRazorComponents<CalorEase.Components.App>().AddInteractiveServerRenderMode();

app.Run();
