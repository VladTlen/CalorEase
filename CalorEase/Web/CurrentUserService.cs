using Domain.Entities;
using Infrastucture.Data;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CalorEase.Web;

public sealed class CurrentUserService(
	AuthenticationStateProvider authenticationStateProvider,
	CalorEaseDbContext db)
{
	public async Task<UserEntity?> GetUserAsync(CancellationToken ct = default)
	{
		var state = await authenticationStateProvider.GetAuthenticationStateAsync();
		var value = state.User.FindFirstValue(ClaimTypes.NameIdentifier);
		if (!Guid.TryParse(value, out var userId))
			return null;

		return await db.Users
			.Include(x => x.Group)
			.Include(x => x.Profile)
			.FirstOrDefaultAsync(x => x.Id == userId, ct);
	}

	public async Task<Guid?> GetGroupIdAsync(CancellationToken ct = default) =>
		(await GetUserAsync(ct))?.GroupId;
}
