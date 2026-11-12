using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CalorEase.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProcessingController : ControllerBase
{
	private readonly IProcessingService _processingService;
	private readonly IEmailAccountRepository _emailAccountRepository;
	private readonly ILogger<ProcessingController> _logger;

	public ProcessingController(
		IProcessingService processingService,
		IEmailAccountRepository emailAccountRepository,
		ILogger<ProcessingController> logger)
	{
		_processingService = processingService;
		_emailAccountRepository = emailAccountRepository;
		_logger = logger;
	}

	/// <summary>
	/// Запускает обработку новых писем (получение, парсинг, матчинг, сохранение)
	/// </summary>
	[HttpPost("process")]
	public async Task<IActionResult> ProcessEmails(CancellationToken ct)
	{
		_logger.LogInformation("➡️ Запрос на обработку писем получен");
		try
		{
			var account = await _emailAccountRepository.GetActiveAsync(ct);
			if (account is null)
				return NotFound(new { error = "Активный email-ящик не найден" });

			await _processingService.ProcessAsync(account, ct);
			_logger.LogInformation("✅ Обработка писем завершена успешно");
			return Ok(new { message = "Обработка писем завершена" });
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "❌ Ошибка при обработке писем");
			return StatusCode(500, new { error = "Внутренняя ошибка сервера" });
		}
	}

	/// <summary>
	/// Запускает повторный матчинг для чеков с отсутствующими продуктами
	/// </summary>
	[HttpPost("rematch")]
	public async Task<IActionResult> Rematch(CancellationToken ct)
	{
		_logger.LogInformation("➡️ Запрос на повторный матчинг получен");
		try
		{
			await _processingService.RematchAsync(ct);
			_logger.LogInformation("✅ Повторный матчинг завершён");
			return Ok(new { message = "Повторный матчинг завершён" });
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "❌ Ошибка при повторном матчинге");
			return StatusCode(500, new { error = "Внутренняя ошибка сервера" });
		}
	}
}
