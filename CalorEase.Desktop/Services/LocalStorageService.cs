using CalorEase.Desktop.Data;
using CalorEase.Desktop.Enums;
using CalorEase.Desktop.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CalorEase.Desktop.Services;

public class LocalStorageService
{
	private readonly LocalDbContext _context;

	public LocalStorageService(LocalDbContext context)
	{
		_context = context;
	}

	public async Task AddConsumptionAsync(Guid productId, double quantity, DateTime? consumedAt = null)
	{
		var record = new ConsumptionRecord
		{
			ProductId = productId,
			Quantity = quantity,
			ConsumedAt = consumedAt ?? DateTime.Now
		};
		await _context.Consumptions.AddAsync(record);
		await _context.SaveChangesAsync();
	}

	public async Task AddConsumptionsAsync(IEnumerable<ConsumptionRecord> records)
	{
		await _context.Consumptions.AddRangeAsync(records);
		await _context.SaveChangesAsync();
	}

	public async Task<List<ConsumptionRecord>> GetConsumptionsForPeriodAsync(DateTime from, DateTime to)
	{
		return await _context.Consumptions
			.Where(c => c.ConsumedAt >= from && c.ConsumedAt <= to)
			.OrderBy(c => c.ConsumedAt)
			.ToListAsync();
	}

	public async Task<List<ConsumptionRecord>> GetConsumptionsForDateAsync(DateTime dateTime)
	{
		var start = dateTime.Date;
		var end = start.AddDays(1);
		return await _context.Consumptions
			.Where(c => c.ConsumedAt >= start && c.ConsumedAt <= end)
			.OrderBy(c => c.ConsumedAt)
			.ToListAsync();
	}

	public async Task<double> GetTotalConsumedAsync(Guid productId)
	{
		return await _context.Consumptions
			.Where(c => c.ProductId == productId)
			.SumAsync(c => c.Quantity);
	}

	public async Task<ProductConsumptionSettings?> GetProductConsumptionSettingsAsync(Guid productId)
	{
		var rec = await _context.ConsumptionSettings.FindAsync(productId);
		if (rec == null) return null;

		return new ProductConsumptionSettings
		{
			ProductId = rec.ProductId,
			Mode = (ConsumptionModeType)rec.Mode,
			Quantity = rec.Quantity,
			Unit = rec.Unit,
			ActiveForAllDays = rec.ActiveForAllDays,
			DaysOfWeek = CsvToDaysOfWeek(rec.DaysOfWeekCsv),
			ApplyOnPurchase = rec.ApplyOnPurchase
		};
	}

	public async Task SaveProductConsumptionSettingsAsync(ProductConsumptionSettings settings)
	{
		var rec = await _context.ConsumptionSettings.FindAsync(settings.ProductId);
		if (rec == null)
		{
			rec = new ProductConsumptionSettingsRecord
			{
				ProductId = settings.ProductId,
				Mode = (int)settings.Mode,
				Quantity = settings.Quantity,
				Unit = settings.Unit,
				ActiveForAllDays = settings.ActiveForAllDays,
				DaysOfWeekCsv = DaysOfWeekToCsv(settings.DaysOfWeek),
				ApplyOnPurchase = settings.ApplyOnPurchase
			};
			await _context.ConsumptionSettings.AddAsync(rec);
		}
		else
		{
			rec.Mode = (int)settings.Mode;
			rec.Quantity = settings.Quantity;
			rec.Unit = settings.Unit;
			rec.ActiveForAllDays = settings.ActiveForAllDays;
			rec.DaysOfWeekCsv = DaysOfWeekToCsv(settings.DaysOfWeek);
			rec.ApplyOnPurchase = settings.ApplyOnPurchase;
			_context.ConsumptionSettings.Update(rec);
		}
		await _context.SaveChangesAsync();
	}

	// --- helpers -----------------------------------------------------------

	private static string? DaysOfWeekToCsv(List<DayOfWeek>? days)
	{
		if (days == null || days.Count == 0) return null;
		return string.Join(',', days.ConvertAll(d => ((int)d).ToString()));
	}

	private static List<DayOfWeek>? CsvToDaysOfWeek(string? csv)
	{
		if (string.IsNullOrWhiteSpace(csv)) return null;
		var parts = csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		var list = new List<DayOfWeek>();
		foreach (var p in parts)
		{
			if (int.TryParse(p, out var v) && Enum.IsDefined(typeof(DayOfWeek), v))
			{
				list.Add((DayOfWeek)v);
			}
		}
		return list.Count > 0 ? list : null;
	}
}
