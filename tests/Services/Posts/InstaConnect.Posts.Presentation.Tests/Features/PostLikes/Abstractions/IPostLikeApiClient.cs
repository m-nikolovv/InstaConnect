using System.Net;

using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Presentation.Features.Exceptions.Models;
using InstaConnect.Posts.Presentation.Features.PostLikes.Models.Responses;

namespace InstaConnect.Posts.Presentation.Tests.Functional.Features.PostLikes.Abstractions;

public interface IPostLikeApiClient
{
	public Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(GetAllPostLikesApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(GetAllPostLikesApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<GetAllPostLikesApiResponse> GetAllAsync(GetAllPostLikesApiRequest request, CancellationToken cancellationToken);
	public Task<GetAllPostLikesApiResponse> GetAllAsync(GetAllPostLikesApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetAllStatusCodeAsync(GetAllPostLikesApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetAllStatusCodeAsync(GetAllPostLikesApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetAllForUserProblemDetailsAsync(GetAllPostLikesForUserApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetAllForUserProblemDetailsAsync(GetAllPostLikesForUserApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<GetAllPostLikesForUserApiResponse> GetAllForUserAsync(GetAllPostLikesForUserApiRequest request, CancellationToken cancellationToken);
	public Task<GetAllPostLikesForUserApiResponse> GetAllForUserAsync(GetAllPostLikesForUserApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetAllForUserStatusCodeAsync(GetAllPostLikesForUserApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetAllForUserStatusCodeAsync(GetAllPostLikesForUserApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetByIdProblemDetailsAsync(GetPostLikeByIdApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetByIdProblemDetailsAsync(GetPostLikeByIdApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<GetPostLikeByIdApiResponse> GetByIdAsync(GetPostLikeByIdApiRequest request, CancellationToken cancellationToken);
	public Task<GetPostLikeByIdApiResponse> GetByIdAsync(GetPostLikeByIdApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetByIdStatusCodeAsync(GetPostLikeByIdApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetByIdStatusCodeAsync(GetPostLikeByIdApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> AddProblemDetailsAsync(AddPostLikeApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> AddProblemDetailsAsync(AddPostLikeApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<AddPostLikeApiResponse> AddAsync(AddPostLikeApiRequest request, CancellationToken cancellationToken);
	public Task<AddPostLikeApiResponse> AddAsync(AddPostLikeApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> AddStatusCodeAsync(AddPostLikeApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> AddStatusCodeAsync(AddPostLikeApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> DeleteCurrentProblemDetailsAsync(DeleteCurrentPostLikeApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> DeleteCurrentProblemDetailsAsync(DeleteCurrentPostLikeApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task DeleteCurrentAsync(DeleteCurrentPostLikeApiRequest request, CancellationToken cancellationToken);
	public Task DeleteCurrentAsync(DeleteCurrentPostLikeApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> DeleteCurrentStatusCodeAsync(DeleteCurrentPostLikeApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> DeleteCurrentStatusCodeAsync(DeleteCurrentPostLikeApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
}
