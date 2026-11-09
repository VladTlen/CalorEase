using Shared;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace CalorEase.Desktop.Services;

public class ApiClient
{
	private readonly HttpClient _httpClient;

	public ApiClient(HttpClient httpClient)
	{
		_httpClient = httpClient;
	}

	public async Task<ProductDto?> GetProductAsync(Guid id, CancellationToken ct = default)
	{
		return await _httpClient.GetFromJsonAsync<ProductDto>($"api/products/{id}", ct);
	}

	public async Task UpdateProductAsync(Guid id, UpdateProductDto dto, CancellationToken ct = default)
	{
		var res = await _httpClient.PutAsJsonAsync($"api/products/{id}", dto, ct);
		res.EnsureSuccessStatusCode();
	}

	public async Task<List<ProductDto>> GetProductsAsync()
	{
		return await _httpClient.GetFromJsonAsync<List<ProductDto>>("api/products") ?? new();
	}

	public async Task<List<ProductQuantityDto>> GetProductQuantitiesAsync()
	{
		return await _httpClient.GetFromJsonAsync<List<ProductQuantityDto>>("api/purchases") ?? new();
	}

	public async Task<List<PurchasesReportDto>> GetPurchasesReportAsync(DateTime from, DateTime to)
	{
		var url = $"/api/purchases/report-by-dates?from={from:O}&to={to:O}";
		var resp = await _httpClient.GetFromJsonAsync<List<PurchasesReportDto>>(url);
		return resp ?? new List<PurchasesReportDto>();
	}
}
