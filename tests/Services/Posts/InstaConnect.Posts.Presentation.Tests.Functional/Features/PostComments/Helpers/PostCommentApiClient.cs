using System.Net;

using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Presentation.Features.Exceptions.Models;
using InstaConnect.Common.Presentation.Tests.Features.Abstractions;
using InstaConnect.Posts.Presentation.Features.PostComments.Models.Responses;
using InstaConnect.Posts.Presentation.Features.PostComments.Utilities;
using InstaConnect.Posts.Presentation.Tests.Functional.Features.PostComments.Abstractions;

namespace InstaConnect.Posts.Presentation.Tests.Functional.Features.PostComments.Helpers;

internal class PostCommentApiClient : IPostCommentApiClient
{
	private readonly IApiClient _apiClient;

	public PostCommentApiClient(IApiClient apiClient)
	{
		_apiClient = apiClient;
	}

	public async Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(
		GetAllPostCommentsApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(
		GetAllPostCommentsApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<GetAllPostCommentsApiResponse> GetAllAsync(
		GetAllPostCommentsApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetAllPostCommentsApiResponse>(response, cancellationToken);
	}

	public async Task<GetAllPostCommentsApiResponse> GetAllAsync(
		GetAllPostCommentsApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetAllPostCommentsApiResponse>(response, cancellationToken);
	}

	public async Task<HttpStatusCode> GetAllStatusCodeAsync(
		GetAllPostCommentsApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> GetAllStatusCodeAsync(
		GetAllPostCommentsApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> GetAllResponseMessageAsync(
		GetAllPostCommentsApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostCommentRouteFactory.GetRoute(request);

		return await _apiClient
			.GetAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> GetAllResponseMessageAsync(
		GetAllPostCommentsApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = PostCommentRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.GetAsync(route, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetAllForUserProblemDetailsAsync(
		GetAllPostCommentsForUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetAllForUserProblemDetailsAsync(
		GetAllPostCommentsForUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<GetAllPostCommentsForUserApiResponse> GetAllForUserAsync(
		GetAllPostCommentsForUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetAllPostCommentsForUserApiResponse>(response, cancellationToken);
	}

	public async Task<GetAllPostCommentsForUserApiResponse> GetAllForUserAsync(
		GetAllPostCommentsForUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetAllPostCommentsForUserApiResponse>(response, cancellationToken);
	}

	public async Task<HttpStatusCode> GetAllForUserStatusCodeAsync(
		GetAllPostCommentsForUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> GetAllForUserStatusCodeAsync(
		GetAllPostCommentsForUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> GetAllForUserResponseMessageAsync(
		GetAllPostCommentsForUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostCommentRouteFactory.GetRoute(request);

		return await _apiClient
			.GetAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> GetAllForUserResponseMessageAsync(
		GetAllPostCommentsForUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = PostCommentRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.GetAsync(route, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetByIdProblemDetailsAsync(
		GetPostCommentByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetByIdProblemDetailsAsync(
		GetPostCommentByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<GetPostCommentByIdApiResponse> GetByIdAsync(
		GetPostCommentByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetPostCommentByIdApiResponse>(response, cancellationToken);
	}

	public async Task<GetPostCommentByIdApiResponse> GetByIdAsync(
		GetPostCommentByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetPostCommentByIdApiResponse>(response, cancellationToken);
	}

	public async Task<HttpStatusCode> GetByIdStatusCodeAsync(
		GetPostCommentByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> GetByIdStatusCodeAsync(
		GetPostCommentByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> GetByIdResponseMessageAsync(
		GetPostCommentByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostCommentRouteFactory.GetRoute(request);

		return await _apiClient
			.GetAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> GetByIdResponseMessageAsync(
		GetPostCommentByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = PostCommentRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.GetAsync(route, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> AddProblemDetailsAsync(
		AddPostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> AddProblemDetailsAsync(
		AddPostCommentApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<AddPostCommentApiResponse> AddAsync(
		AddPostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<AddPostCommentApiResponse>(response, cancellationToken);
	}

	public async Task<AddPostCommentApiResponse> AddAsync(
		AddPostCommentApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetFromJsonAsync<AddPostCommentApiResponse>(response, cancellationToken);
	}

	public async Task<HttpStatusCode> AddStatusCodeAsync(
		AddPostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> AddStatusCodeAsync(
		AddPostCommentApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> AddResponseMessageAsync(
		AddPostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostCommentRouteFactory.GetRoute(request);

		return await _apiClient
			.PostAsync(route, request.Form.GetContent(), cancellationToken);
	}

	private async Task<HttpResponseMessage> AddResponseMessageAsync(
		AddPostCommentApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = PostCommentRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.PostAsync(route, request.Form.GetContent(), cancellationToken);
	}

	public async Task<ApplicationProblemDetails> UpdateProblemDetailsAsync(
		UpdatePostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await UpdateResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> UpdateProblemDetailsAsync(
		UpdatePostCommentApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await UpdateResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<UpdatePostCommentApiResponse> UpdateAsync(
		UpdatePostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await UpdateResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<UpdatePostCommentApiResponse>(response, cancellationToken);
	}

	public async Task<UpdatePostCommentApiResponse> UpdateAsync(
		UpdatePostCommentApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await UpdateResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetFromJsonAsync<UpdatePostCommentApiResponse>(response, cancellationToken);
	}

	public async Task<HttpStatusCode> UpdateStatusCodeAsync(
		UpdatePostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await UpdateResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> UpdateStatusCodeAsync(
		UpdatePostCommentApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await UpdateResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> UpdateResponseMessageAsync(
		UpdatePostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostCommentRouteFactory.GetRoute(request);

		return await _apiClient
			.PutAsJsonAsync(route, request.Body, cancellationToken);
	}

	private async Task<HttpResponseMessage> UpdateResponseMessageAsync(
		UpdatePostCommentApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = PostCommentRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.PutAsJsonAsync(route, request.Body, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> DeleteProblemDetailsAsync(
		DeletePostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await DeleteResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> DeleteProblemDetailsAsync(
		DeletePostCommentApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await DeleteResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task DeleteAsync(
		DeletePostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		await DeleteResponseMessageAsync(request, cancellationToken);
	}

	public async Task DeleteAsync(
		DeletePostCommentApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		await DeleteResponseMessageAsync(request, accessToken, cancellationToken);
	}

	public async Task<HttpStatusCode> DeleteStatusCodeAsync(
		DeletePostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await DeleteResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> DeleteStatusCodeAsync(
		DeletePostCommentApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await DeleteResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> DeleteResponseMessageAsync(
		DeletePostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostCommentRouteFactory.GetRoute(request);

		return await _apiClient
			.DeleteAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> DeleteResponseMessageAsync(
		DeletePostCommentApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = PostCommentRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.DeleteAsync(route, cancellationToken);
	}
}
