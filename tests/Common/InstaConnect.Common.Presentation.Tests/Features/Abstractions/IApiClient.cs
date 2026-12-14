using System.Net;

using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Presentation.Features.Exceptions.Models;

using Microsoft.Net.Http.Headers;

namespace InstaConnect.Common.Presentation.Tests.Features.Abstractions;

public interface IApiClient
{
	public IApiClient WithAuthorization(AccessToken accessToken);

	public IApiClient WithCookies(params Cookie[] cookies);

	public Task<HttpResponseMessage> GetAsync(string route, CancellationToken cancellationToken);

	public Task<HttpResponseMessage> DeleteAsync(string route, CancellationToken cancellationToken);

	public Task<HttpResponseMessage> PostAsync(string route, HttpContent? content, CancellationToken cancellationToken);

	public Task<HttpResponseMessage> PutAsync(string route, HttpContent? content, CancellationToken cancellationToken);

	public Task<HttpResponseMessage> PostAsJsonAsync<T>(string route, T value, CancellationToken cancellationToken);

	public Task<HttpResponseMessage> PutAsJsonAsync<T>(string route, T value, CancellationToken cancellationToken);

	public Task<T> GetFromJsonAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken);

	public Task<ApplicationProblemDetails> GetProblemDetailsFromJsonAsync(HttpResponseMessage response, CancellationToken cancellationToken);

	public HttpStatusCode GetStatusCode(HttpResponseMessage response);

	public SetCookieHeaderValue GetCookie(HttpResponseMessage response, string key);
}
