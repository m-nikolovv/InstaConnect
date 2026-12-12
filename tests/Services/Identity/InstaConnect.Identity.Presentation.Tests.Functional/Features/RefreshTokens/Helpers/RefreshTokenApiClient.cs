using System.Net;

using InstaConnect.Common.Presentation.Features.Exceptions.Models;
using InstaConnect.Common.Presentation.Tests.Features.Abstractions;
using InstaConnect.Identity.Presentation.Features.RefreshTokens.Models.Requests;
using InstaConnect.Identity.Presentation.Features.RefreshTokens.Models.Responses;
using InstaConnect.Identity.Presentation.Features.RefreshTokens.Utilities;
using InstaConnect.Identity.Presentation.Tests.Features.RefreshTokens.Models;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.RefreshTokens.Abstractions;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.RefreshTokens.Extensions;

namespace InstaConnect.Identity.Presentation.Tests.Functional.Features.RefreshTokens.Helpers;

internal class RefreshTokenApiClient : IRefreshTokenApiClient
{
	private readonly IApiClient _apiClient;

	public RefreshTokenApiClient(IApiClient apiClient)
	{
		_apiClient = apiClient;
	}

	public async Task<ApplicationProblemDetails> IssueProblemDetailsAsync(
		IssueRefreshTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await IssueResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<IssueRefreshTokenApiResponse> IssueAsync(
		IssueRefreshTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await IssueResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<IssueRefreshTokenApiResponse>(response, cancellationToken);
	}

	public async Task<RefreshTokenCookieApiResponse> IssueCookieResponseAsync(
		IssueRefreshTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await IssueResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetRefreshTokenCookieApiResponse(response);
	}

	public async Task<HttpStatusCode> IssueStatusCodeAsync(
		IssueRefreshTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await IssueResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> IssueResponseMessageAsync(
		IssueRefreshTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = RefreshTokenRouteFactory.GetRoute(request);

		return await _apiClient
			.PostAsJsonAsync(route, request.Body, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> RotateWithoutCookiesProblemDetailsAsync(
		RotateRefreshTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await RotateWithoutCookiesResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> RotateProblemDetailsAsync(
		RotateRefreshTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await RotateResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<RotateRefreshTokenApiResponse> RotateAsync(
		RotateRefreshTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await RotateResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<RotateRefreshTokenApiResponse>(response, cancellationToken);
	}

	public async Task<RefreshTokenCookieApiResponse> RotateCookieResponseAsync(
		RotateRefreshTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await RotateResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetRefreshTokenCookieApiResponse(response);
	}

	public async Task<HttpStatusCode> RotateWithoutCookiesStatusCodeAsync(
		RotateRefreshTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await RotateWithoutCookiesResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> RotateStatusCodeAsync(
		RotateRefreshTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await RotateResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> RotateWithoutCookiesResponseMessageAsync(
		RotateRefreshTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = RefreshTokenRouteFactory.GetRoute(request);

		return await _apiClient
			.PostAsync(route, null, cancellationToken);
	}

	private async Task<HttpResponseMessage> RotateResponseMessageAsync(
		RotateRefreshTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = RefreshTokenRouteFactory.GetRoute(request);

		return await _apiClient
			.WithCookies(
				new(RefreshTokenCookieKeys.Id, request.Id),
				new(RefreshTokenCookieKeys.Value, request.Value))
			.PostAsync(route, null, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> DeleteCurrentWithoutCookiesProblemDetailsAsync(
		DeleteCurrentRefreshTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await DeleteCurrentWithoutCookiesResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> DeleteCurrentProblemDetailsAsync(
		DeleteCurrentRefreshTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await DeleteCurrentResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task DeleteCurrentAsync(
		DeleteCurrentRefreshTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		await DeleteCurrentResponseMessageAsync(request, cancellationToken);
	}

	public async Task<RefreshTokenCookieApiResponse> DeleteCurrentCookieResponseAsync(
		DeleteCurrentRefreshTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await DeleteCurrentResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetRefreshTokenCookieApiResponse(response);
	}

	public async Task<HttpStatusCode> DeleteCurrentWithoutCookiesStatusCodeAsync(
		DeleteCurrentRefreshTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await DeleteCurrentWithoutCookiesResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> DeleteCurrentStatusCodeAsync(
		DeleteCurrentRefreshTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await DeleteCurrentResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}
	private async Task<HttpResponseMessage> DeleteCurrentWithoutCookiesResponseMessageAsync(
		DeleteCurrentRefreshTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = RefreshTokenRouteFactory.GetRoute(request);

		return await _apiClient
			.DeleteAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> DeleteCurrentResponseMessageAsync(
		DeleteCurrentRefreshTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = RefreshTokenRouteFactory.GetRoute(request);

		return await _apiClient
			.WithCookies(
				new(RefreshTokenCookieKeys.Id, request.Id),
				new(RefreshTokenCookieKeys.Value, request.Value))
			.DeleteAsync(route, cancellationToken);
	}
}
