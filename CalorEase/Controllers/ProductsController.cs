using Application.Interfaces.Repositories;
using Microsoft.AspNetCore.Mvc;
using Shared;

namespace CalorEase.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
	private readonly IProductRepository _productRepository;

	public ProductsController(IProductRepository productRepository)
	{
		_productRepository = productRepository;
	}

	[HttpGet("{id:guid}")]
	public async Task<IActionResult> GetProduct(Guid id, CancellationToken ct)
	{
		var p = await _productRepository.GetByIdAsync(id, ct);
		if (p == null) return NotFound();
		var dto = new ProductDto
		{
			Id = p.Id,
			DisplayName = p.DisplayName,
			NameAliases = p.NameAliases,
			Kcal = p.Kcal,
			Protein = p.Protein,
			Fat = p.Fat,
			Carb = p.Carb,
			DefaultUnit = p.DefaultUnit,
			UnitSize = p.UnitSize,
			ShelfLifeDays = p.ShelfLifeDays
		};
		return Ok(dto);
	}

	[HttpGet]
	public async Task<IActionResult> GetProducts(CancellationToken ct)
	{
		var products = await _productRepository.GetActiveProductsAsync(ct);
		var dtos = products.Select(p => new ProductDto
		{
			Id = p.Id,
			DisplayName = p.DisplayName,
			NameAliases = p.NameAliases,
			Kcal = p.Kcal,
			Protein = p.Protein,
			Fat = p.Fat,
			Carb = p.Carb,
			DefaultUnit = p.DefaultUnit,
			UnitSize = p.UnitSize
		});
		return Ok(dtos);
	}

	[HttpPut("{id:guid}")]
	public async Task<IActionResult> UpdateProduct(Guid id, [FromBody] UpdateProductDto dto, CancellationToken ct)
	{
		var product = await _productRepository.GetByIdAsync(id, ct);
		if (product == null) return NotFound();

		product.Kcal = dto.Kcal;
		product.Protein = dto.Protein;
		product.Fat = dto.Fat;
		product.Carb = dto.Carb;
		product.ShelfLifeDays = dto.ShelfLifeDays;
		if (dto.DefaultUnit.HasValue) product.DefaultUnit = dto.DefaultUnit.Value;
		product.UnitSize = dto.UnitSize;
		product.UpdatedAt = DateTime.UtcNow;

		await _productRepository.UpdateAsync(product, ct);

		return NoContent();
	}
}
