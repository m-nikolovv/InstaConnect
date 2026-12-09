using System.Net;

using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Presentation.Features.Exceptions.Models;
using InstaConnect.Posts.Presentation.Features.PostComments.Models.Responses;

namespace InstaConnect.Posts.Presentation.Tests.Functional.Features.PostComments.Abstractions;

public interface IPostCommentApiClient
{
	public Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(GetAllPostCommentsApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(GetAllPostCommentsApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<GetAllPostCommentsApiResponse> GetAllAsync(GetAllPostCommentsApiRequest request, CancellationToken cancellationToken);
	public Task<GetAllPostCommentsApiResponse> GetAllAsync(GetAllPostCommentsApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetAllStatusCodeAsync(GetAllPostCommentsApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetAllStatusCodeAsync(GetAllPostCommentsApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetAllForUserProblemDetailsAsync(GetAllPostCommentsForUserApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetAllForUserProblemDetailsAsync(GetAllPostCommentsForUserApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<GetAllPostCommentsForUserApiResponse> GetAllForUserAsync(GetAllPostCommentsForUserApiRequest request, CancellationToken cancellationToken);
	public Task<GetAllPostCommentsForUserApiResponse> GetAllForUserAsync(GetAllPostCommentsForUserApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetAllForUserStatusCodeAsync(GetAllPostCommentsForUserApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetAllForUserStatusCodeAsync(GetAllPostCommentsForUserApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetByIdProblemDetailsAsync(GetPostCommentByIdApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetByIdProblemDetailsAsync(GetPostCommentByIdApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<GetPostCommentByIdApiResponse> GetByIdAsync(GetPostCommentByIdApiRequest request, CancellationToken cancellationToken);
	public Task<GetPostCommentByIdApiResponse> GetByIdAsync(GetPostCommentByIdApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetByIdStatusCodeAsync(GetPostCommentByIdApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetByIdStatusCodeAsync(GetPostCommentByIdApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> AddProblemDetailsAsync(AddPostCommentApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> AddProblemDetailsAsync(AddPostCommentApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<AddPostCommentApiResponse> AddAsync(AddPostCommentApiRequest request, CancellationToken cancellationToken);
	public Task<AddPostCommentApiResponse> AddAsync(AddPostCommentApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> AddStatusCodeAsync(AddPostCommentApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> AddStatusCodeAsync(AddPostCommentApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> UpdateProblemDetailsAsync(UpdatePostCommentApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> UpdateProblemDetailsAsync(UpdatePostCommentApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<UpdatePostCommentApiResponse> UpdateAsync(UpdatePostCommentApiRequest request, CancellationToken cancellationToken);
	public Task<UpdatePostCommentApiResponse> UpdateAsync(UpdatePostCommentApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> UpdateStatusCodeAsync(UpdatePostCommentApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> UpdateStatusCodeAsync(UpdatePostCommentApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> DeleteProblemDetailsAsync(DeletePostCommentApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> DeleteProblemDetailsAsync(DeletePostCommentApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task DeleteAsync(DeletePostCommentApiRequest request, CancellationToken cancellationToken);
	public Task DeleteAsync(DeletePostCommentApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> DeleteStatusCodeAsync(DeletePostCommentApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> DeleteStatusCodeAsync(DeletePostCommentApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
}
