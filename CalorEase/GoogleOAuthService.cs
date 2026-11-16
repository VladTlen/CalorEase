using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace CalorEase;

public sealed class GoogleOAuthService(HttpClient httpClient)
{
	public const string LoginCallbackPath = "/auth/google/callback";
	public const string MailCallbackPath = "/auth/google/mail/callback";
	public const string LoginScope = "openid email profile";
	public const string MailScope = "openid email profile https://www.googleapis.com/auth/gmail.readonly";

	public string ClientId =>
		Environment.GetEnvironmentVariable("GOOGLE_CLIENT_ID")
		?? throw new InvalidOperationException("GOOGLE_CLIENT_ID не задан.");

	public string ClientSecret =>
		Environment.GetEnvironmentVariable("GOOGLE_CLIENT_SECRET")
		?? throw new InvalidOperationException("GOOGLE_CLIENT_SECRET не задан.");

	public string BuildAuthorizationUrl(string redirectUri, string state, string scope, bool offline)
	{
		var query = new Dictionary<string, string?>
		{
			["client_id"] = ClientId,
			["redirect_uri"] = redirectUri,
			["response_type"] = "code",
			["scope"] = scope,
			["state"] = state,
			["access_type"] = offline ? "offline" : "online",
			["prompt"] = offline ? "consent" : "select_account",
			["include_granted_scopes"] = "true"
		};

		return "https://accounts.google.com/o/oauth2/v2/auth?" +
			string.Join("&", query.Select(x =>
				$"{Uri.EscapeDataString(x.Key)}={Uri.EscapeDataString(x.Value ?? "")}"));
	}

	public async Task<GoogleTokenResult> ExchangeCodeAsync(
		string code,
		string redirectUri,
		CancellationToken ct)
	{
		using var request = new HttpRequestMessage(
			HttpMethod.Post,
			"https://oauth2.googleapis.com/token")
		{
			Content = new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["code"] = code,
				["client_id"] = ClientId,
				["client_secret"] = ClientSecret,
				["redirect_uri"] = redirectUri,
				["grant_type"] = "authorization_code"
			})
		};

		using var response = await httpClient.SendAsync(request, ct);
		var body = await response.Content.ReadAsStringAsync(ct);
		if (!response.IsSuccessStatusCode)
			throw new InvalidOperationException($"Google token error {(int)response.StatusCode}: {body}");

		using var document = JsonDocument.Parse(body);
		return ReadToken(document.RootElement);
	}

	public async Task<GoogleTokenResult> RefreshAsync(string refreshToken, CancellationToken ct)
	{
		using var request = new HttpRequestMessage(
			HttpMethod.Post,
			"https://oauth2.googleapis.com/token")
		{
			Content = new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["client_id"] = ClientId,
				["client_secret"] = ClientSecret,
				["refresh_token"] = refreshToken,
				["grant_type"] = "refresh_token"
			})
		};

		using var response = await httpClient.SendAsync(request, ct);
		var body = await response.Content.ReadAsStringAsync(ct);
		if (!response.IsSuccessStatusCode)
			throw new InvalidOperationException($"Google refresh error {(int)response.StatusCode}: {body}");

		using var document = JsonDocument.Parse(body);
		return ReadToken(document.RootElement);
	}

	public async Task<GoogleUserInfo> GetUserInfoAsync(string accessToken, CancellationToken ct)
	{
		using var request = new HttpRequestMessage(
			HttpMethod.Get,
			"https://openidconnect.googleapis.com/v1/userinfo");
		request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

		using var response = await httpClient.SendAsync(request, ct);
		var body = await response.Content.ReadAsStringAsync(ct);
		if (!response.IsSuccessStatusCode)
			throw new InvalidOperationException($"Google userinfo error {(int)response.StatusCode}: {body}");

		var info = JsonSerializer.Deserialize<GoogleUserInfo>(body, new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true
		});

		return info ?? throw new InvalidOperationException("Google userinfo пустой.");
	}

	private static GoogleTokenResult ReadToken(JsonElement root)
	{
		var accessToken = root.GetProperty("access_token").GetString()
			?? throw new InvalidOperationException("Google token без access_token.");
		var refreshToken = root.TryGetProperty("refresh_token", out var refresh)
			? refresh.GetString()
			: null;
		var expiresIn = root.TryGetProperty("expires_in", out var expires)
			? expires.GetInt32()
			: 3600;

		return new GoogleTokenResult(accessToken, refreshToken, DateTime.UtcNow.AddSeconds(expiresIn));
	}
}

public sealed record GoogleTokenResult(
	string AccessToken,
	string? RefreshToken,
	DateTime ExpiresAt);

public sealed class GoogleUserInfo
{
	public string Sub { get; set; } = "";
	public string Email { get; set; } = "";
	public string? Name { get; set; }
}
