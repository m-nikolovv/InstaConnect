using System.Net;

using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Presentation.Features.Exceptions.Models;
using InstaConnect.Common.Presentation.Tests.Features.Abstractions;
using InstaConnect.Follows.Presentation.Features.Follows.Models.Responses;
using InstaConnect.Follows.Presentation.Features.Follows.Utilities;
using InstaConnect.Follows.Presentation.Tests.Functional.Features.Follows.Abstractions;

namespace InstaConnect.Follows.Presentation.Tests.Functional.Features.Follows.Helpers;

internal class FollowApiClient : IFollowApiClient
{
	private readonly IApiClient _apiClient;

	public FollowApiClient(IApiClient apiClient)
	{
		_apiClient = apiClient;
	}

	public async Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(
		GetAllFollowsApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(
		GetAllFollowsApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<GetAllFollowsApiResponse> GetAllAsync(
		GetAllFollowsApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetAllFollowsApiResponse>(response, cancellationToken);
	}

	public async Task<GetAllFollowsApiResponse> GetAllAsync(
		GetAllFollowsApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetAllFollowsApiResponse>(response, cancellationToken);
	}

	public async Task<HttpStatusCode> GetAllStatusCodeAsync(
		GetAllFollowsApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> GetAllStatusCodeAsync(
		GetAllFollowsApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> GetAllResponseMessageAsync(
		GetAllFollowsApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = FollowRouteFactory.GetRoute(request);

		return await _apiClient
			.GetAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> GetAllResponseMessageAsync(
		GetAllFollowsApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = FollowRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.GetAsync(route, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetAllForFollowingProblemDetailsAsync(
		GetAllFollowsForFollowingApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForFollowingResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetAllForFollowingProblemDetailsAsync(
		GetAllFollowsForFollowingApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForFollowingResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<GetAllFollowsForFollowingApiResponse> GetAllForFollowingAsync(
		GetAllFollowsForFollowingApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForFollowingResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetAllFollowsForFollowingApiResponse>(response, cancellationToken);
	}

	public async Task<GetAllFollowsForFollowingApiResponse> GetAllForFollowingAsync(
		GetAllFollowsForFollowingApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForFollowingResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetAllFollowsForFollowingApiResponse>(response, cancellationToken);
	}

	public async Task<HttpStatusCode> GetAllForFollowingStatusCodeAsync(
		GetAllFollowsForFollowingApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForFollowingResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> GetAllForFollowingStatusCodeAsync(
		GetAllFollowsForFollowingApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForFollowingResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> GetAllForFollowingResponseMessageAsync(
		GetAllFollowsForFollowingApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = FollowRouteFactory.GetRoute(request);

		return await _apiClient
			.GetAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> GetAllForFollowingResponseMessageAsync(
		GetAllFollowsForFollowingApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = FollowRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.GetAsync(route, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetByIdProblemDetailsAsync(
		GetFollowByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetByIdProblemDetailsAsync(
		GetFollowByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<GetFollowByIdApiResponse> GetByIdAsync(
		GetFollowByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetFollowByIdApiResponse>(response, cancellationToken);
	}

	public async Task<GetFollowByIdApiResponse> GetByIdAsync(
		GetFollowByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetFollowByIdApiResponse>(response, cancellationToken);
	}

	public async Task<HttpStatusCode> GetByIdStatusCodeAsync(
		GetFollowByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> GetByIdStatusCodeAsync(
		GetFollowByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> GetByIdResponseMessageAsync(
		GetFollowByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = FollowRouteFactory.GetRoute(request);

		return await _apiClient
			.GetAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> GetByIdResponseMessageAsync(
		GetFollowByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = FollowRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.GetAsync(route, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> AddProblemDetailsAsync(
		AddFollowApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> AddProblemDetailsAsync(
		AddFollowApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<AddFollowApiResponse> AddAsync(
		AddFollowApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<AddFollowApiResponse>(response, cancellationToken);
	}

	public async Task<AddFollowApiResponse> AddAsync(
		AddFollowApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetFromJsonAsync<AddFollowApiResponse>(response, cancellationToken);
	}

	public async Task<HttpStatusCode> AddStatusCodeAsync(
		AddFollowApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> AddStatusCodeAsync(
		AddFollowApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> AddResponseMessageAsync(
		AddFollowApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = FollowRouteFactory.GetRoute(request);

		return await _apiClient
			.PostAsJsonAsync(route, request.Body, cancellationToken);
	}

	private async Task<HttpResponseMessage> AddResponseMessageAsync(
		AddFollowApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = FollowRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.PostAsJsonAsync(route, request.Body, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> DeleteCurrentProblemDetailsAsync(
		DeleteCurrentFollowApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await DeleteCurrentResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> DeleteCurrentProblemDetailsAsync(
		DeleteCurrentFollowApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await DeleteCurrentResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task DeleteCurrentAsync(
		DeleteCurrentFollowApiRequest request,
		CancellationToken cancellationToken)
	{
		await DeleteCurrentResponseMessageAsync(request, cancellationToken);
	}

	public async Task DeleteCurrentAsync(
		DeleteCurrentFollowApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		await DeleteCurrentResponseMessageAsync(request, accessToken, cancellationToken);
	}

	public async Task<HttpStatusCode> DeleteCurrentStatusCodeAsync(
		DeleteCurrentFollowApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await DeleteCurrentResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> DeleteCurrentStatusCodeAsync(
		DeleteCurrentFollowApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await DeleteCurrentResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> DeleteCurrentResponseMessageAsync(
		DeleteCurrentFollowApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = FollowRouteFactory.GetRoute(request);

		return await _apiClient
			.DeleteAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> DeleteCurrentResponseMessageAsync(
		DeleteCurrentFollowApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = FollowRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.DeleteAsync(route, cancellationToken);
	}
}
