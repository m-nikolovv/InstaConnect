using System.Net;
using System.Security.Claims;

using InstaConnect.Common.Infrastructure.Features.AccessTokens.Abstractions;
using InstaConnect.Common.Presentation.Features.Exceptions.Models;
using InstaConnect.Common.Presentation.Tests.Features.Extensions;
using InstaConnect.Posts.Presentation.Features.PostComments.Models.Responses;
using InstaConnect.Posts.Presentation.Features.PostComments.Utilities;
using InstaConnect.Posts.Presentation.Tests.Functional.Features.PostComments.Abstractions;

namespace InstaConnect.Posts.Presentation.Tests.Functional.Features.PostComments.Helpers;

internal class PostCommentApiClient : IPostCommentApiClient
{
	private readonly HttpClient _httpClient;
	private readonly IBaseAccessTokenGenerator _baseAccessTokenGenerator;

	public PostCommentApiClient(
		HttpClient httpClient,
		IBaseAccessTokenGenerator baseAccessTokenGenerator)
	{
		_httpClient = httpClient;
		_baseAccessTokenGenerator = baseAccessTokenGenerator;
	}

	public async Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(
		GetAllPostCommentsApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(
		GetAllPostCommentsApiRequest request,
		ICollection<Claim> claims,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, claims, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task<GetAllPostCommentsApiResponse> GetAllAsync(
		GetAllPostCommentsApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, cancellationToken);

		return await response.GetFromJsonAsync<GetAllPostCommentsApiResponse>(cancellationToken);
	}

	public async Task<GetAllPostCommentsApiResponse> GetAllAsync(
		GetAllPostCommentsApiRequest request,
		ICollection<Claim> claims,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, claims, cancellationToken);

		return await response.GetFromJsonAsync<GetAllPostCommentsApiResponse>(cancellationToken);
	}

	public async Task<HttpStatusCode> GetAllStatusCodeAsync(
		GetAllPostCommentsApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, cancellationToken);

		return response.GetStatusCode();
	}

	public async Task<HttpStatusCode> GetAllStatusCodeAsync(
		GetAllPostCommentsApiRequest request,
		ICollection<Claim> claims,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, claims, cancellationToken);

		return response.GetStatusCode();
	}

	private async Task<HttpResponseMessage> GetAllResponseMessageAsync(
		GetAllPostCommentsApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostCommentRouteFactory.GetRoute(request);

		return await _httpClient
			.GetAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> GetAllResponseMessageAsync(
		GetAllPostCommentsApiRequest request,
		ICollection<Claim> claims,
		CancellationToken cancellationToken)
	{
		var route = PostCommentRouteFactory.GetRoute(request);

		return await _httpClient
			.WithAuthorization(claims, _baseAccessTokenGenerator)
			.GetAsync(route, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetAllForUserProblemDetailsAsync(
		GetAllPostCommentsForUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetAllForUserProblemDetailsAsync(
		GetAllPostCommentsForUserApiRequest request,
		ICollection<Claim> claims,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, claims, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task<GetAllPostCommentsForUserApiResponse> GetAllForUserAsync(
		GetAllPostCommentsForUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, cancellationToken);

		return await response.GetFromJsonAsync<GetAllPostCommentsForUserApiResponse>(cancellationToken);
	}

	public async Task<GetAllPostCommentsForUserApiResponse> GetAllForUserAsync(
		GetAllPostCommentsForUserApiRequest request,
		ICollection<Claim> claims,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, claims, cancellationToken);

		return await response.GetFromJsonAsync<GetAllPostCommentsForUserApiResponse>(cancellationToken);
	}

	public async Task<HttpStatusCode> GetAllForUserStatusCodeAsync(
		GetAllPostCommentsForUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, cancellationToken);

		return response.GetStatusCode();
	}

	public async Task<HttpStatusCode> GetAllForUserStatusCodeAsync(
		GetAllPostCommentsForUserApiRequest request,
		ICollection<Claim> claims,
		CancellationToken cancellationToken)
	{
		var response = await GetAllForUserResponseMessageAsync(request, claims, cancellationToken);

		return response.GetStatusCode();
	}

	private async Task<HttpResponseMessage> GetAllForUserResponseMessageAsync(
		GetAllPostCommentsForUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostCommentRouteFactory.GetRoute(request);

		return await _httpClient
			.GetAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> GetAllForUserResponseMessageAsync(
		GetAllPostCommentsForUserApiRequest request,
		ICollection<Claim> claims,
		CancellationToken cancellationToken)
	{
		var route = PostCommentRouteFactory.GetRoute(request);

		return await _httpClient
			.WithAuthorization(claims, _baseAccessTokenGenerator)
			.GetAsync(route, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetByIdProblemDetailsAsync(
		GetPostCommentByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetByIdProblemDetailsAsync(
		GetPostCommentByIdApiRequest request,
		ICollection<Claim> claims,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, claims, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task<GetPostCommentByIdApiResponse> GetByIdAsync(
		GetPostCommentByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, cancellationToken);

		return await response.GetFromJsonAsync<GetPostCommentByIdApiResponse>(cancellationToken);
	}

	public async Task<GetPostCommentByIdApiResponse> GetByIdAsync(
		GetPostCommentByIdApiRequest request,
		ICollection<Claim> claims,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, claims, cancellationToken);

		return await response.GetFromJsonAsync<GetPostCommentByIdApiResponse>(cancellationToken);
	}

	public async Task<HttpStatusCode> GetByIdStatusCodeAsync(
		GetPostCommentByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, cancellationToken);

		return response.GetStatusCode();
	}

	public async Task<HttpStatusCode> GetByIdStatusCodeAsync(
		GetPostCommentByIdApiRequest request,
		ICollection<Claim> claims,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, claims, cancellationToken);

		return response.GetStatusCode();
	}

	private async Task<HttpResponseMessage> GetByIdResponseMessageAsync(
		GetPostCommentByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostCommentRouteFactory.GetRoute(request);

		return await _httpClient
			.GetAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> GetByIdResponseMessageAsync(
		GetPostCommentByIdApiRequest request,
		ICollection<Claim> claims,
		CancellationToken cancellationToken)
	{
		var route = PostCommentRouteFactory.GetRoute(request);

		return await _httpClient
			.WithAuthorization(claims, _baseAccessTokenGenerator)
			.GetAsync(route, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> AddProblemDetailsAsync(
		AddPostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task<ApplicationProblemDetails> AddProblemDetailsAsync(
		AddPostCommentApiRequest request,
		ICollection<Claim> claims,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, claims, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task<AddPostCommentApiResponse> AddAsync(
		AddPostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return await response.GetFromJsonAsync<AddPostCommentApiResponse>(cancellationToken);
	}

	public async Task<AddPostCommentApiResponse> AddAsync(
		AddPostCommentApiRequest request,
		ICollection<Claim> claims,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, claims, cancellationToken);

		return await response.GetFromJsonAsync<AddPostCommentApiResponse>(cancellationToken);
	}

	public async Task<HttpStatusCode> AddStatusCodeAsync(
		AddPostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return response.GetStatusCode();
	}

	public async Task<HttpStatusCode> AddStatusCodeAsync(
		AddPostCommentApiRequest request,
		ICollection<Claim> claims,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, claims, cancellationToken);

		return response.GetStatusCode();
	}

	private async Task<HttpResponseMessage> AddResponseMessageAsync(
		AddPostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostCommentRouteFactory.GetRoute(request);

		return await _httpClient
			.PostAsync(route, request.Form.GetContent(), cancellationToken);
	}

	private async Task<HttpResponseMessage> AddResponseMessageAsync(
		AddPostCommentApiRequest request,
		ICollection<Claim> claims,
		CancellationToken cancellationToken)
	{
		var route = PostCommentRouteFactory.GetRoute(request);

		return await _httpClient
			.WithAuthorization(claims, _baseAccessTokenGenerator)
			.PostAsync(route, request.Form.GetContent(), cancellationToken);
	}

	public async Task<ApplicationProblemDetails> UpdateProblemDetailsAsync(
		UpdatePostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await UpdateResponseMessageAsync(request, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task<ApplicationProblemDetails> UpdateProblemDetailsAsync(
		UpdatePostCommentApiRequest request,
		ICollection<Claim> claims,
		CancellationToken cancellationToken)
	{
		var response = await UpdateResponseMessageAsync(request, claims, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task<UpdatePostCommentApiResponse> UpdateAsync(
		UpdatePostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await UpdateResponseMessageAsync(request, cancellationToken);

		return await response.GetFromJsonAsync<UpdatePostCommentApiResponse>(cancellationToken);
	}

	public async Task<UpdatePostCommentApiResponse> UpdateAsync(
		UpdatePostCommentApiRequest request,
		ICollection<Claim> claims,
		CancellationToken cancellationToken)
	{
		var response = await UpdateResponseMessageAsync(request, claims, cancellationToken);

		return await response.GetFromJsonAsync<UpdatePostCommentApiResponse>(cancellationToken);
	}

	public async Task<HttpStatusCode> UpdateStatusCodeAsync(
		UpdatePostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await UpdateResponseMessageAsync(request, cancellationToken);

		return response.GetStatusCode();
	}

	public async Task<HttpStatusCode> UpdateStatusCodeAsync(
		UpdatePostCommentApiRequest request,
		ICollection<Claim> claims,
		CancellationToken cancellationToken)
	{
		var response = await UpdateResponseMessageAsync(request, claims, cancellationToken);

		return response.GetStatusCode();
	}

	private async Task<HttpResponseMessage> UpdateResponseMessageAsync(
		UpdatePostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostCommentRouteFactory.GetRoute(request);

		return await _httpClient
			.PutAsJsonAsync(route, request.Body, cancellationToken);
	}

	private async Task<HttpResponseMessage> UpdateResponseMessageAsync(
		UpdatePostCommentApiRequest request,
		ICollection<Claim> claims,
		CancellationToken cancellationToken)
	{
		var route = PostCommentRouteFactory.GetRoute(request);

		return await _httpClient
			.WithAuthorization(claims, _baseAccessTokenGenerator)
			.PutAsJsonAsync(route, request.Body, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> DeleteProblemDetailsAsync(
		DeletePostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await DeleteResponseMessageAsync(request, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task<ApplicationProblemDetails> DeleteProblemDetailsAsync(
		DeletePostCommentApiRequest request,
		ICollection<Claim> claims,
		CancellationToken cancellationToken)
	{
		var response = await DeleteResponseMessageAsync(request, claims, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task DeleteAsync(
		DeletePostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		await DeleteResponseMessageAsync(request, cancellationToken);
	}

	public async Task DeleteAsync(
		DeletePostCommentApiRequest request,
		ICollection<Claim> claims,
		CancellationToken cancellationToken)
	{
		await DeleteResponseMessageAsync(request, claims, cancellationToken);
	}

	public async Task<HttpStatusCode> DeleteStatusCodeAsync(
		DeletePostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await DeleteResponseMessageAsync(request, cancellationToken);

		return response.GetStatusCode();
	}

	public async Task<HttpStatusCode> DeleteStatusCodeAsync(
		DeletePostCommentApiRequest request,
		ICollection<Claim> claims,
		CancellationToken cancellationToken)
	{
		var response = await DeleteResponseMessageAsync(request, claims, cancellationToken);

		return response.GetStatusCode();
	}

	private async Task<HttpResponseMessage> DeleteResponseMessageAsync(
		DeletePostCommentApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = PostCommentRouteFactory.GetRoute(request);

		return await _httpClient
			.DeleteAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> DeleteResponseMessageAsync(
		DeletePostCommentApiRequest request,
		ICollection<Claim> claims,
		CancellationToken cancellationToken)
	{
		var route = PostCommentRouteFactory.GetRoute(request);

		return await _httpClient
			.WithAuthorization(claims, _baseAccessTokenGenerator)
			.DeleteAsync(route, cancellationToken);
	}
}
