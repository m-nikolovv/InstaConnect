using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;

using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Domain.Features.Common.Extensions;
using InstaConnect.Common.Presentation.Features.Exceptions.Models;
using InstaConnect.Common.Presentation.Tests.Features.Abstractions;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Net.Http.Headers;

namespace InstaConnect.Common.Presentation.Tests.Features.Helpers;

public class ApiClient : IApiClient
{
	private readonly HttpClient _httpClient;

	public ApiClient(HttpClient httpClient)
	{
		_httpClient = httpClient;
	}

	public IApiClient WithAuthorization(AccessToken accessToken)
	{
		_httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
			JwtBearerDefaults.AuthenticationScheme,
			accessToken.Value);

		return this;
	}

	public IApiClient WithCookies(params Cookie[] cookies)
	{
		const string CookieHeader = "Cookie";
		const string Format = "{0}={1}";

		var cookieHeader = cookies.Select(cookie => Format.FormatCurrentCulture(cookie.Name, cookie.Value)).JoinWithSemicolon();

		_httpClient.DefaultRequestHeaders.Remove(CookieHeader);
		_httpClient.DefaultRequestHeaders.TryAddWithoutValidation(CookieHeader, cookieHeader);

		return this;
	}

	public async Task<HttpResponseMessage> GetAsync(string route, CancellationToken cancellationToken)
	{
		return await _httpClient.GetAsync(route, cancellationToken);
	}

	public async Task<HttpResponseMessage> DeleteAsync(string route, CancellationToken cancellationToken)
	{
		return await _httpClient.DeleteAsync(route, cancellationToken);
	}

	public async Task<HttpResponseMessage> PostAsync(string route, HttpContent? content, CancellationToken cancellationToken)
	{
		return await _httpClient.PostAsync(route, content, cancellationToken);
	}

	public async Task<HttpResponseMessage> PutAsync(string route, HttpContent? content, CancellationToken cancellationToken)
	{
		return await _httpClient.PutAsync(route, content, cancellationToken);
	}

	public async Task<HttpResponseMessage> PostAsJsonAsync<T>(string route, T value, CancellationToken cancellationToken)
	{
		return await _httpClient.PostAsJsonAsync(route, value, cancellationToken);
	}

	public async Task<HttpResponseMessage> PutAsJsonAsync<T>(string route, T value, CancellationToken cancellationToken)
	{
		return await _httpClient.PutAsJsonAsync(route, value, cancellationToken);
	}

	public async Task<T> GetFromJsonAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
	{
		var options = new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true,
			Converters = { new JsonStringEnumConverter() }
		};

		return (await response.Content.ReadFromJsonAsync<T>(options, cancellationToken))!;
	}

	public async Task<ApplicationProblemDetails> GetProblemDetailsFromJsonAsync(HttpResponseMessage response, CancellationToken cancellationToken)
	{
		return await GetFromJsonAsync<ApplicationProblemDetails>(response, cancellationToken);
	}

	public HttpStatusCode GetStatusCode(HttpResponseMessage response)
	{
		return response.StatusCode;
	}

	public SetCookieHeaderValue GetCookie(HttpResponseMessage response, string key)
	{
		const string SetCookieHeader = "Set-Cookie";

		return response.Headers
			.GetValues(SetCookieHeader)
			.Select(header => SetCookieHeaderValue.Parse(header))
			.Single(cookie => cookie.Name == key);
	}
}
