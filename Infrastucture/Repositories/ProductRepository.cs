using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastucture.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastucture.Repositories;

public class ProductRepository : IProductRepository
{
	private readonly CalorEaseDbContext _db;
	private readonly ILogger<ProductRepository> _logger;

	public ProductRepository(CalorEaseDbContext db, ILogger<ProductRepository> logger)
	{
		_db = db;
		_logger = logger;
	}

	public async Task<List<ProductEntity>> GetActiveProductsAsync(CancellationToken ct = default)
	{
		try
		{
			return await _db.Products
				.Where(p => p.IsActive && !p.IsIgnored)
				.ToListAsync(ct);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Ошибка при загрузке активных продуктов");
			throw;
		}
	}

	public async Task<List<ProductEntity>> GetProductsAsync(CancellationToken ct = default)
	{
		try
		{
			return await _db.Products
				.Where(p => !p.IsIgnored)
				.ToListAsync(ct);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Ошибка при загрузке продуктов");
			throw;
		}
	}

	public async Task<ProductEntity?> GetByIdAsync(Guid id, CancellationToken ct = default)
	{
		try
		{
			return await _db.Products
				.FirstOrDefaultAsync(p => p.Id == id && !p.IsIgnored, ct);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Ошибка при получении продукта по Id: {ProductId}", id);
			throw;
		}
	}

	public Task AddAsync(ProductEntity entity, CancellationToken ct = default)
	{
		_db.Products.Add(entity);
		return Task.CompletedTask;
	}

	public async Task UpdateAsync(ProductEntity entity, CancellationToken ct = default)
	{
		try
		{
			_db.Products.Update(entity);
			await _db.SaveChangesAsync(ct);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Ошибка при обновлении продукта Id: {ProductId}", entity.Id);
			throw;
		}
	}
}
