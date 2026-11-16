using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;
using Infrastucture.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text;

namespace CalorEase;

[ApiController]
[ApiExplorerSettings(IgnoreApi = true)]
public sealed class AccountController(
	CalorEaseDbContext db,
	GoogleOAuthService google,
	IPasswordProtector passwordProtector,
	ILogger<AccountController> logger) : ControllerBase
{
	private const string StateCookie = "calorease_oauth_state";
	private const string ModeCookie = "calorease_oauth_mode";

	[HttpGet("/account")]
	public async Task<IActionResult> Account(CancellationToken ct)
	{
		if (User.Identity?.IsAuthenticated != true)
			return Content(Page(
				"CalorEase",
				"<h1>CalorEase</h1><p>Войдите, чтобы подключить почту.</p>" +
				"<a class=\"button\" href=\"/auth/google/login\">Войти через Google</a>"), "text/html");

		var userId = GetUserId();
		if (userId is null)
			return Redirect("/account");

		var user = await db.Users
			.Include(x => x.Group)
			.FirstOrDefaultAsync(x => x.Id == userId.Value, ct);
		if (user is null)
		{
			await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
			return Redirect("/account");
		}

		var account = await db.EmailAccounts
			.Where(x => x.OwnerUserId == user.Id)
			.OrderByDescending(x => x.CreatedAt)
			.FirstOrDefaultAsync(ct);

		var body = new StringBuilder();
		body.AppendLine("<h1>CalorEase</h1>");
		body.AppendLine($"<p>Вы вошли как <b>{Html(User.Identity.Name ?? user.DisplayName ?? "пользователь")}</b>.</p>");
		body.AppendLine($"<p>Группа: <b>{Html(user.Group?.Name ?? "не создана")}</b></p>");

		if (account is null)
		{
			body.AppendLine("<p>Почта ещё не подключена.</p>");
			body.AppendLine("<a class=\"button\" href=\"/auth/google/mail\">Подключить Gmail</a>");
		}
		else
		{
			body.AppendLine($"<p>Почта: <b>{Html(account.EmailAddress)}</b></p>");
			body.AppendLine($"<p>Тип доступа: <b>{account.AuthType}</b></p>");
			body.AppendLine($"<p>Статус: <b>{(account.IsActive ? "активна" : "отключена")}</b></p>");
			body.AppendLine("<a class=\"button\" href=\"/auth/google/mail\">Переподключить Gmail</a>");
		}

		return Content(Page("CalorEase", body.ToString()), "text/html");
	}

	[HttpGet("/auth/logout")]
	public async Task<IActionResult> Logout()
	{
		await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
		return Redirect("/account");
	}

	[HttpGet("/auth/google/login")]
	public IActionResult Login()
	{
		var state = Guid.NewGuid().ToString("N");
		StoreState(state, "login");
		return Redirect(google.BuildAuthorizationUrl(
			BuildRedirectUri(GoogleOAuthService.LoginCallbackPath),
			state,
			GoogleOAuthService.LoginScope,
			offline: false));
	}

	[HttpGet("/auth/google/callback")]
	public async Task<IActionResult> LoginCallback(
		string? code,
		string? state,
		CancellationToken ct)
	{
		if (!ValidateState(state, "login"))
			return BadRequest("Неверный OAuth state.");
		if (string.IsNullOrWhiteSpace(code))
			return BadRequest("Google не вернул code.");

		try
		{
			var token = await google.ExchangeCodeAsync(
				code,
				BuildRedirectUri(GoogleOAuthService.LoginCallbackPath),
				ct);
			var info = await google.GetUserInfoAsync(token.AccessToken, ct);
			if (string.IsNullOrWhiteSpace(info.Email) || string.IsNullOrWhiteSpace(info.Sub))
				return BadRequest("Google не вернул email/sub.");

			var login = await db.UserLogins
				.Include(x => x.User)
				.ThenInclude(x => x.Group)
				.FirstOrDefaultAsync(x => x.Provider == "google" && x.ProviderSubject == info.Sub, ct);

			var user = login?.User;
			if (user is null)
			{
				user = await db.Users
					.Include(x => x.Group)
					.FirstOrDefaultAsync(x => x.UserEmailAccounts
						.Any(a => a.EmailAccount.EmailAddress == info.Email.ToLowerInvariant()), ct);

				if (user is null)
				{
					user = new UserEntity { DisplayName = info.Name ?? info.Email };
					db.Users.Add(user);
				}

				db.UserLogins.Add(new UserLoginEntity
				{
					UserId = user.Id,
					Provider = "google",
					ProviderSubject = info.Sub,
					Email = info.Email.ToLowerInvariant()
				});
			}

			EnsureGroup(user);
			await db.SaveChangesAsync(ct);

			var claims = new List<Claim>
			{
				new(ClaimTypes.NameIdentifier, user.Id.ToString()),
				new(ClaimTypes.Name, info.Email),
				new(ClaimTypes.Email, info.Email)
			};
			var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
			await HttpContext.SignInAsync(
				CookieAuthenticationDefaults.AuthenticationScheme,
				new ClaimsPrincipal(identity),
				new AuthenticationProperties { IsPersistent = true, ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30) });

			var hasMail = await db.EmailAccounts.AnyAsync(x => x.OwnerUserId == user.Id, ct);
			return Redirect(hasMail ? "/dashboard" : "/account");
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "Google login failed");
			return Content(Page("Ошибка", $"<p>Не удалось войти: {Html(ex.GetBaseException().Message)}</p>"), "text/html");
		}
	}

	[Authorize]
	[HttpGet("/auth/google/mail")]
	public IActionResult ConnectMail()
	{
		var state = Guid.NewGuid().ToString("N");
		StoreState(state, "mail");
		return Redirect(google.BuildAuthorizationUrl(
			BuildRedirectUri(GoogleOAuthService.MailCallbackPath),
			state,
			GoogleOAuthService.MailScope,
			offline: true));
	}

	[Authorize]
	[HttpGet("/auth/google/mail/callback")]
	public async Task<IActionResult> ConnectMailCallback(
		string? code,
		string? state,
		CancellationToken ct)
	{
		if (!ValidateState(state, "mail"))
			return BadRequest("Неверный OAuth state.");
		if (string.IsNullOrWhiteSpace(code))
			return BadRequest("Google не вернул code.");

		var userId = GetUserId();
		if (userId is null)
			return Redirect("/account");

		try
		{
			var token = await google.ExchangeCodeAsync(
				code,
				BuildRedirectUri(GoogleOAuthService.MailCallbackPath),
				ct);
			var info = await google.GetUserInfoAsync(token.AccessToken, ct);
			var user = await db.Users
				.Include(x => x.Group)
				.FirstOrDefaultAsync(x => x.Id == userId.Value, ct);
			if (user is null)
				return Unauthorized();

			EnsureGroup(user);

			var email = info.Email.ToLowerInvariant();
			var account = await db.EmailAccounts
				.FirstOrDefaultAsync(x => x.EmailAddress == email, ct);

			if (account is null)
			{
				account = new EmailAccountEntity
				{
					EmailAddress = email,
					OwnerUserId = user.Id,
					GroupId = user.GroupId,
					ImapHost = "imap.gmail.com",
					Provider = EmailProvider.Google,
					AuthType = EmailAuthType.OAuth,
					IsActive = true
				};
				db.EmailAccounts.Add(account);
			}
			else
			{
				account.OwnerUserId = user.Id;
				account.GroupId = user.GroupId;
				account.Provider = EmailProvider.Google;
				account.AuthType = EmailAuthType.OAuth;
				account.ImapHost = "imap.gmail.com";
				account.IsActive = true;
			}

			if (string.IsNullOrWhiteSpace(token.RefreshToken) &&
				string.IsNullOrWhiteSpace(account.EncryptedRefreshToken))
				return BadRequest("Google не вернул refresh_token. Попробуйте подключить почту ещё раз с подтверждением доступа.");

			if (!string.IsNullOrWhiteSpace(token.RefreshToken))
				account.EncryptedRefreshToken = passwordProtector.Protect(token.RefreshToken);

			account.OAuthScopes = GoogleOAuthService.MailScope;
			account.OAuthTokenExpiresAt = token.ExpiresAt;
			account.OAuthLastError = null;
			account.EncryptedPassword = "";

			if (!await db.UserEmailAccountAccess.AnyAsync(
					x => x.UserId == user.Id && x.EmailAccountId == account.Id, ct))
			{
				db.UserEmailAccountAccess.Add(new UserEmailAccountAccessEntity
				{
					UserId = user.Id,
					EmailAccountId = account.Id,
					Role = AccessRole.Owner
				});
			}

			await db.SaveChangesAsync(ct);
			return Redirect("/dashboard");
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "Google mail connection failed");
			return Content(Page("Ошибка", $"<p>Не удалось подключить почту: {Html(ex.GetBaseException().Message)}</p>"), "text/html");
		}
	}

	private void EnsureGroup(UserEntity user)
	{
		if (user.GroupId.HasValue)
			return;

		var group = new GroupEntity
		{
			Name = "Моя группа"
		};
		db.Groups.Add(group);
		user.Group = group;
		user.GroupId = group.Id;
	}

	private Guid? GetUserId() =>
		Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

	private string BuildRedirectUri(string path) =>
		(Environment.GetEnvironmentVariable("APP_PUBLIC_URL") ?? $"{Request.Scheme}://{Request.Host}")
		.TrimEnd('/') + path;

	private void StoreState(string state, string mode)
	{
		var options = new CookieOptions
		{
			HttpOnly = true,
			Secure = Request.IsHttps,
			SameSite = SameSiteMode.Lax,
			Expires = DateTimeOffset.UtcNow.AddMinutes(10)
		};
		Response.Cookies.Append(StateCookie, state, options);
		Response.Cookies.Append(ModeCookie, mode, options);
	}

	private bool ValidateState(string? state, string expectedMode)
	{
		var expectedState = Request.Cookies[StateCookie];
		var mode = Request.Cookies[ModeCookie];
		Response.Cookies.Delete(StateCookie);
		Response.Cookies.Delete(ModeCookie);
		return !string.IsNullOrWhiteSpace(state)
			&& string.Equals(state, expectedState, StringComparison.Ordinal)
			&& string.Equals(mode, expectedMode, StringComparison.Ordinal);
	}

	private static string Html(string value) =>
		System.Net.WebUtility.HtmlEncode(value);

	private static string Page(string title, string body) => $$"""
		<!doctype html>
		<html lang="ru">
		<head>
		<meta charset="utf-8">
		<meta name="viewport" content="width=device-width, initial-scale=1">
		<title>{{title}}</title>
		<style>
		body{font-family:system-ui,sans-serif;max-width:720px;margin:40px auto;padding:0 20px;color:#17202a}
		.button{display:inline-block;background:#1a73e8;color:white;padding:12px 18px;border-radius:8px;text-decoration:none}
		</style>
		</head>
		<body>{{body}}</body>
		</html>
		""";
}
