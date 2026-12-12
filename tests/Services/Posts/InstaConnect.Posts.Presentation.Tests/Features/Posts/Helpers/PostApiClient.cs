using System.Net;

using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Presentation.Features.Exceptions.Models;
using InstaConnect.Common.Presentation.Tests.Features.Abstractions;
using InstaConnect.Posts.Presentation.Features.Posts.Models.Responses;
using InstaConnect.Posts.Presentation.Features.Posts.Utilities;
using InstaConnect.Posts.Presentation.Tests.Functional.Features.Posts.Abstractions;

namespace InstaConnect.Posts.Presentation.Tests.Functional.Features.Posts.Helpers;

internal class PostApiClient : IPostApiClient
{
	private readonly IApiClient _apiClient;

	public PostApiClient(IApiClient apiClient)
	{
		_apiClient = apiClient;
	}

	public async Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(
		GetAllPostsApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(
		GetAllPostsApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<GetAllPostsApiResponse> GetAllAsync(
		GetAllPostsApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetAllPostsApiResponse>(response, cancellationToken);
	}

	public async Task<GetAllPostsApiResponse> GetAllAsync(
		GetAllPostsApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetAllPostsApiResponse>(response, cancellationToken);
	}

	public async Task<HttpStatusCode> GetAllStatusCodeAsync(
		GetAllPostsApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> GetAllStatusCodeAsync(
		GetAllPostsApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> GetAllResponseMessageAsync(
		GetAllPostsApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostRouteFactory.GetRoute(request);

		return await _apiClient
			.GetAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> GetAllResponseMessageAsync(
		GetAllPostsApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = PostRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.GetAsync(route, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetAllForUserProblemDetailsAsync(
		GetAllPostsForUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetAllForUserProblemDetailsAsync(
		GetAllPostsForUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<GetAllPostsForUserApiResponse> GetAllForUserAsync(
		GetAllPostsForUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetAllPostsForUserApiResponse>(response, cancellationToken);
	}

	public async Task<GetAllPostsForUserApiResponse> GetAllForUserAsync(
		GetAllPostsForUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetAllPostsForUserApiResponse>(response, cancellationToken);
	}

	public async Task<HttpStatusCode> GetAllForUserStatusCodeAsync(
		GetAllPostsForUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> GetAllForUserStatusCodeAsync(
		GetAllPostsForUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> GetAllForUserResponseMessageAsync(
		GetAllPostsForUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostRouteFactory.GetRoute(request);

		return await _apiClient
			.GetAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> GetAllForUserResponseMessageAsync(
		GetAllPostsForUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = PostRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.GetAsync(route, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetByIdProblemDetailsAsync(
		GetPostByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetByIdProblemDetailsAsync(
		GetPostByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<GetPostByIdApiResponse> GetByIdAsync(
		GetPostByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetPostByIdApiResponse>(response, cancellationToken);
	}

	public async Task<GetPostByIdApiResponse> GetByIdAsync(
		GetPostByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetPostByIdApiResponse>(response, cancellationToken);
	}

	public async Task<HttpStatusCode> GetByIdStatusCodeAsync(
		GetPostByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> GetByIdStatusCodeAsync(
		GetPostByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> GetByIdResponseMessageAsync(
		GetPostByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostRouteFactory.GetRoute(request);

		return await _apiClient
			.GetAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> GetByIdResponseMessageAsync(
		GetPostByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = PostRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.GetAsync(route, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> AddProblemDetailsAsync(
		AddPostApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> AddProblemDetailsAsync(
		AddPostApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<AddPostApiResponse> AddAsync(
		AddPostApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<AddPostApiResponse>(response, cancellationToken);
	}

	public async Task<AddPostApiResponse> AddAsync(
		AddPostApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetFromJsonAsync<AddPostApiResponse>(response, cancellationToken);
	}

	public async Task<HttpStatusCode> AddStatusCodeAsync(
		AddPostApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> AddStatusCodeAsync(
		AddPostApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> AddResponseMessageAsync(
		AddPostApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostRouteFactory.GetRoute(request);

		return await _apiClient
			.PostAsync(route, request.Form.GetContent(), cancellationToken);
	}

	private async Task<HttpResponseMessage> AddResponseMessageAsync(
		AddPostApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = PostRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.PostAsync(route, request.Form.GetContent(), cancellationToken);
	}

	public async Task<ApplicationProblemDetails> UpdateProblemDetailsAsync(
		UpdatePostApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await UpdateResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> UpdateProblemDetailsAsync(
		UpdatePostApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await UpdateResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<UpdatePostApiResponse> UpdateAsync(
		UpdatePostApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await UpdateResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<UpdatePostApiResponse>(response, cancellationToken);
	}

	public async Task<UpdatePostApiResponse> UpdateAsync(
		UpdatePostApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await UpdateResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetFromJsonAsync<UpdatePostApiResponse>(response, cancellationToken);
	}

	public async Task<HttpStatusCode> UpdateStatusCodeAsync(
		UpdatePostApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await UpdateResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> UpdateStatusCodeAsync(
		UpdatePostApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await UpdateResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> UpdateResponseMessageAsync(
		UpdatePostApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostRouteFactory.GetRoute(request);

		return await _apiClient
			.PutAsJsonAsync(route, request.Body, cancellationToken);
	}

	private async Task<HttpResponseMessage> UpdateResponseMessageAsync(
		UpdatePostApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = PostRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.PutAsJsonAsync(route, request.Body, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> DeleteProblemDetailsAsync(
		DeletePostApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await DeleteResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> DeleteProblemDetailsAsync(
		DeletePostApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await DeleteResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task DeleteAsync(
		DeletePostApiRequest request,
		CancellationToken cancellationToken)
	{
		await DeleteResponseMessageAsync(request, cancellationToken);
	}

	public async Task DeleteAsync(
		DeletePostApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		await DeleteResponseMessageAsync(request, accessToken, cancellationToken);
	}

	public async Task<HttpStatusCode> DeleteStatusCodeAsync(
		DeletePostApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await DeleteResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> DeleteStatusCodeAsync(
		DeletePostApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await DeleteResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> DeleteResponseMessageAsync(
		DeletePostApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostRouteFactory.GetRoute(request);

		return await _apiClient
			.DeleteAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> DeleteResponseMessageAsync(
		DeletePostApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = PostRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.DeleteAsync(route, cancellationToken);
	}
}
