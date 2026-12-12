using System.Net;

using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Presentation.Features.Exceptions.Models;
using InstaConnect.Common.Presentation.Tests.Features.Abstractions;
using InstaConnect.Posts.Presentation.Features.PostCommentLikes.Models.Responses;
using InstaConnect.Posts.Presentation.Features.PostCommentLikes.Utilities;
using InstaConnect.Posts.Presentation.Tests.Functional.Features.PostCommentLikes.Abstractions;

namespace InstaConnect.Posts.Presentation.Tests.Functional.Features.PostCommentLikes.Helpers;

internal class PostCommentLikeApiClient : IPostCommentLikeApiClient
{
	private readonly IApiClient _apiClient;

	public PostCommentLikeApiClient(IApiClient apiClient)
	{
		_apiClient = apiClient;
	}

	public async Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(
		GetAllPostCommentLikesApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(
		GetAllPostCommentLikesApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<GetAllPostCommentLikesApiResponse> GetAllAsync(
		GetAllPostCommentLikesApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetAllPostCommentLikesApiResponse>(response, cancellationToken);
	}

	public async Task<GetAllPostCommentLikesApiResponse> GetAllAsync(
		GetAllPostCommentLikesApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetAllPostCommentLikesApiResponse>(response, cancellationToken);
	}

	public async Task<HttpStatusCode> GetAllStatusCodeAsync(
		GetAllPostCommentLikesApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> GetAllStatusCodeAsync(
		GetAllPostCommentLikesApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> GetAllResponseMessageAsync(
		GetAllPostCommentLikesApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostCommentLikeRouteFactory.GetRoute(request);

		return await _apiClient
			.GetAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> GetAllResponseMessageAsync(
		GetAllPostCommentLikesApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = PostCommentLikeRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.GetAsync(route, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetAllForUserProblemDetailsAsync(
		GetAllPostCommentLikesForUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetAllForUserProblemDetailsAsync(
		GetAllPostCommentLikesForUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<GetAllPostCommentLikesForUserApiResponse> GetAllForUserAsync(
		GetAllPostCommentLikesForUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetAllPostCommentLikesForUserApiResponse>(response, cancellationToken);
	}

	public async Task<GetAllPostCommentLikesForUserApiResponse> GetAllForUserAsync(
		GetAllPostCommentLikesForUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetAllPostCommentLikesForUserApiResponse>(response, cancellationToken);
	}

	public async Task<HttpStatusCode> GetAllForUserStatusCodeAsync(
		GetAllPostCommentLikesForUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> GetAllForUserStatusCodeAsync(
		GetAllPostCommentLikesForUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> GetAllForUserResponseMessageAsync(
		GetAllPostCommentLikesForUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostCommentLikeRouteFactory.GetRoute(request);

		return await _apiClient
			.GetAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> GetAllForUserResponseMessageAsync(
		GetAllPostCommentLikesForUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = PostCommentLikeRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.GetAsync(route, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetByIdProblemDetailsAsync(
		GetPostCommentLikeByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetByIdProblemDetailsAsync(
		GetPostCommentLikeByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<GetPostCommentLikeByIdApiResponse> GetByIdAsync(
		GetPostCommentLikeByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetPostCommentLikeByIdApiResponse>(response, cancellationToken);
	}

	public async Task<GetPostCommentLikeByIdApiResponse> GetByIdAsync(
		GetPostCommentLikeByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetPostCommentLikeByIdApiResponse>(response, cancellationToken);
	}

	public async Task<HttpStatusCode> GetByIdStatusCodeAsync(
		GetPostCommentLikeByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> GetByIdStatusCodeAsync(
		GetPostCommentLikeByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> GetByIdResponseMessageAsync(
		GetPostCommentLikeByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostCommentLikeRouteFactory.GetRoute(request);

		return await _apiClient
			.GetAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> GetByIdResponseMessageAsync(
		GetPostCommentLikeByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = PostCommentLikeRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.GetAsync(route, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> AddProblemDetailsAsync(
		AddPostCommentLikeApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> AddProblemDetailsAsync(
		AddPostCommentLikeApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<AddPostCommentLikeApiResponse> AddAsync(
		AddPostCommentLikeApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<AddPostCommentLikeApiResponse>(response, cancellationToken);
	}

	public async Task<AddPostCommentLikeApiResponse> AddAsync(
		AddPostCommentLikeApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetFromJsonAsync<AddPostCommentLikeApiResponse>(response, cancellationToken);
	}

	public async Task<HttpStatusCode> AddStatusCodeAsync(
		AddPostCommentLikeApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> AddStatusCodeAsync(
		AddPostCommentLikeApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> AddResponseMessageAsync(
		AddPostCommentLikeApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostCommentLikeRouteFactory.GetRoute(request);

		return await _apiClient
			.PostAsync(route, null, cancellationToken);
	}

	private async Task<HttpResponseMessage> AddResponseMessageAsync(
		AddPostCommentLikeApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = PostCommentLikeRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.PostAsync(route, null, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> DeleteCurrentProblemDetailsAsync(
		DeleteCurrentPostCommentLikeApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await DeleteCurrentResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> DeleteCurrentProblemDetailsAsync(
		DeleteCurrentPostCommentLikeApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await DeleteCurrentResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task DeleteCurrentAsync(
		DeleteCurrentPostCommentLikeApiRequest request,
		CancellationToken cancellationToken)
	{
		await DeleteCurrentResponseMessageAsync(request, cancellationToken);
	}

	public async Task DeleteCurrentAsync(
		DeleteCurrentPostCommentLikeApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		await DeleteCurrentResponseMessageAsync(request, accessToken, cancellationToken);
	}

	public async Task<HttpStatusCode> DeleteCurrentStatusCodeAsync(
		DeleteCurrentPostCommentLikeApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await DeleteCurrentResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> DeleteCurrentStatusCodeAsync(
		DeleteCurrentPostCommentLikeApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await DeleteCurrentResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> DeleteCurrentResponseMessageAsync(
		DeleteCurrentPostCommentLikeApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostCommentLikeRouteFactory.GetRoute(request);

		return await _apiClient
			.DeleteAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> DeleteCurrentResponseMessageAsync(
		DeleteCurrentPostCommentLikeApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = PostCommentLikeRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.DeleteAsync(route, cancellationToken);
	}
}
