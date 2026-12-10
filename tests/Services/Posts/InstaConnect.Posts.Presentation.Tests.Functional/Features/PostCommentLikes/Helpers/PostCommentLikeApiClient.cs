using System.Net;

using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Presentation.Features.Exceptions.Models;
using InstaConnect.Common.Presentation.Tests.Features.Extensions;
using InstaConnect.Posts.Presentation.Features.PostCommentLikes.Models.Responses;
using InstaConnect.Posts.Presentation.Features.PostCommentLikes.Utilities;
using InstaConnect.Posts.Presentation.Tests.Functional.Features.PostCommentLikes.Abstractions;

namespace InstaConnect.Posts.Presentation.Tests.Functional.Features.PostCommentLikes.Helpers;

internal class PostCommentLikeApiClient : IPostCommentLikeApiClient
{
	private readonly HttpClient _httpClient;

	public PostCommentLikeApiClient(HttpClient httpClient)
	{
		_httpClient = httpClient;
	}

	public async Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(
		GetAllPostCommentLikesApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(
		GetAllPostCommentLikesApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, accessToken, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task<GetAllPostCommentLikesApiResponse> GetAllAsync(
		GetAllPostCommentLikesApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, cancellationToken);

		return await response.GetFromJsonAsync<GetAllPostCommentLikesApiResponse>(cancellationToken);
	}

	public async Task<GetAllPostCommentLikesApiResponse> GetAllAsync(
		GetAllPostCommentLikesApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, accessToken, cancellationToken);

		return await response.GetFromJsonAsync<GetAllPostCommentLikesApiResponse>(cancellationToken);
	}

	public async Task<HttpStatusCode> GetAllStatusCodeAsync(
		GetAllPostCommentLikesApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, cancellationToken);

		return response.GetStatusCode();
	}

	public async Task<HttpStatusCode> GetAllStatusCodeAsync(
		GetAllPostCommentLikesApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, accessToken, cancellationToken);

		return response.GetStatusCode();
	}

	private async Task<HttpResponseMessage> GetAllResponseMessageAsync(
		GetAllPostCommentLikesApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostCommentLikeRouteFactory.GetRoute(request);

		return await _httpClient
			.GetAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> GetAllResponseMessageAsync(
		GetAllPostCommentLikesApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = PostCommentLikeRouteFactory.GetRoute(request);

		return await _httpClient
			.WithAuthorization(accessToken)
			.GetAsync(route, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetAllForUserProblemDetailsAsync(
		GetAllPostCommentLikesForUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetAllForUserProblemDetailsAsync(
		GetAllPostCommentLikesForUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, accessToken, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task<GetAllPostCommentLikesForUserApiResponse> GetAllForUserAsync(
		GetAllPostCommentLikesForUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, cancellationToken);

		return await response.GetFromJsonAsync<GetAllPostCommentLikesForUserApiResponse>(cancellationToken);
	}

	public async Task<GetAllPostCommentLikesForUserApiResponse> GetAllForUserAsync(
		GetAllPostCommentLikesForUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, accessToken, cancellationToken);

		return await response.GetFromJsonAsync<GetAllPostCommentLikesForUserApiResponse>(cancellationToken);
	}

	public async Task<HttpStatusCode> GetAllForUserStatusCodeAsync(
		GetAllPostCommentLikesForUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, cancellationToken);

		return response.GetStatusCode();
	}

	public async Task<HttpStatusCode> GetAllForUserStatusCodeAsync(
		GetAllPostCommentLikesForUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, accessToken, cancellationToken);

		return response.GetStatusCode();
	}

	private async Task<HttpResponseMessage> GetAllForUserResponseMessageAsync(
		GetAllPostCommentLikesForUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostCommentLikeRouteFactory.GetRoute(request);

		return await _httpClient
			.GetAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> GetAllForUserResponseMessageAsync(
		GetAllPostCommentLikesForUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = PostCommentLikeRouteFactory.GetRoute(request);

		return await _httpClient
			.WithAuthorization(accessToken)
			.GetAsync(route, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetByIdProblemDetailsAsync(
		GetPostCommentLikeByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetByIdProblemDetailsAsync(
		GetPostCommentLikeByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task<GetPostCommentLikeByIdApiResponse> GetByIdAsync(
		GetPostCommentLikeByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, cancellationToken);

		return await response.GetFromJsonAsync<GetPostCommentLikeByIdApiResponse>(cancellationToken);
	}

	public async Task<GetPostCommentLikeByIdApiResponse> GetByIdAsync(
		GetPostCommentLikeByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return await response.GetFromJsonAsync<GetPostCommentLikeByIdApiResponse>(cancellationToken);
	}

	public async Task<HttpStatusCode> GetByIdStatusCodeAsync(
		GetPostCommentLikeByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, cancellationToken);

		return response.GetStatusCode();
	}

	public async Task<HttpStatusCode> GetByIdStatusCodeAsync(
		GetPostCommentLikeByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return response.GetStatusCode();
	}

	private async Task<HttpResponseMessage> GetByIdResponseMessageAsync(
		GetPostCommentLikeByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostCommentLikeRouteFactory.GetRoute(request);

		return await _httpClient
			.GetAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> GetByIdResponseMessageAsync(
		GetPostCommentLikeByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = PostCommentLikeRouteFactory.GetRoute(request);

		return await _httpClient
			.WithAuthorization(accessToken)
			.GetAsync(route, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> AddProblemDetailsAsync(
		AddPostCommentLikeApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task<ApplicationProblemDetails> AddProblemDetailsAsync(
		AddPostCommentLikeApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, accessToken, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task<AddPostCommentLikeApiResponse> AddAsync(
		AddPostCommentLikeApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return await response.GetFromJsonAsync<AddPostCommentLikeApiResponse>(cancellationToken);
	}

	public async Task<AddPostCommentLikeApiResponse> AddAsync(
		AddPostCommentLikeApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, accessToken, cancellationToken);

		return await response.GetFromJsonAsync<AddPostCommentLikeApiResponse>(cancellationToken);
	}

	public async Task<HttpStatusCode> AddStatusCodeAsync(
		AddPostCommentLikeApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return response.GetStatusCode();
	}

	public async Task<HttpStatusCode> AddStatusCodeAsync(
		AddPostCommentLikeApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, accessToken, cancellationToken);

		return response.GetStatusCode();
	}

	private async Task<HttpResponseMessage> AddResponseMessageAsync(
		AddPostCommentLikeApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostCommentLikeRouteFactory.GetRoute(request);

		return await _httpClient
			.PostAsync(route, null, cancellationToken);
	}

	private async Task<HttpResponseMessage> AddResponseMessageAsync(
		AddPostCommentLikeApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = PostCommentLikeRouteFactory.GetRoute(request);

		return await _httpClient
			.WithAuthorization(accessToken)
			.PostAsync(route, null, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> DeleteCurrentProblemDetailsAsync(
		DeleteCurrentPostCommentLikeApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await DeleteCurrentResponseMessageAsync(request, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task<ApplicationProblemDetails> DeleteCurrentProblemDetailsAsync(
		DeleteCurrentPostCommentLikeApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await DeleteCurrentResponseMessageAsync(request, accessToken, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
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

		return response.GetStatusCode();
	}

	public async Task<HttpStatusCode> DeleteCurrentStatusCodeAsync(
		DeleteCurrentPostCommentLikeApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await DeleteCurrentResponseMessageAsync(request, accessToken, cancellationToken);

		return response.GetStatusCode();
	}

	private async Task<HttpResponseMessage> DeleteCurrentResponseMessageAsync(
		DeleteCurrentPostCommentLikeApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostCommentLikeRouteFactory.GetRoute(request);

		return await _httpClient
			.DeleteAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> DeleteCurrentResponseMessageAsync(
		DeleteCurrentPostCommentLikeApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = PostCommentLikeRouteFactory.GetRoute(request);

		return await _httpClient
			.WithAuthorization(accessToken)
			.DeleteAsync(route, cancellationToken);
	}
}
