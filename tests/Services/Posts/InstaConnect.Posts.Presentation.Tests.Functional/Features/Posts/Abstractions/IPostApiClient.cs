using System.Net;
using System.Security.Claims;

using InstaConnect.Common.Presentation.Features.Exceptions.Models;
using InstaConnect.Posts.Presentation.Features.Posts.Models.Responses;

namespace InstaConnect.Posts.Presentation.Tests.Functional.Features.Posts.Abstractions;

public interface IPostApiClient
{
	public Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(GetAllPostsApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(GetAllPostsApiRequest request, ICollection<Claim> claims, CancellationToken cancellationToken);
	public Task<GetAllPostsApiResponse> GetAllAsync(GetAllPostsApiRequest request, CancellationToken cancellationToken);
	public Task<GetAllPostsApiResponse> GetAllAsync(GetAllPostsApiRequest request, ICollection<Claim> claims, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetAllStatusCodeAsync(GetAllPostsApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetAllStatusCodeAsync(GetAllPostsApiRequest request, ICollection<Claim> claims, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetAllForUserProblemDetailsAsync(GetAllPostsForUserApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetAllForUserProblemDetailsAsync(GetAllPostsForUserApiRequest request, ICollection<Claim> claims, CancellationToken cancellationToken);
	public Task<GetAllPostsForUserApiResponse> GetAllForUserAsync(GetAllPostsForUserApiRequest request, CancellationToken cancellationToken);
	public Task<GetAllPostsForUserApiResponse> GetAllForUserAsync(GetAllPostsForUserApiRequest request, ICollection<Claim> claims, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetAllForUserStatusCodeAsync(GetAllPostsForUserApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetAllForUserStatusCodeAsync(GetAllPostsForUserApiRequest request, ICollection<Claim> claims, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetByIdProblemDetailsAsync(GetPostByIdApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetByIdProblemDetailsAsync(GetPostByIdApiRequest request, ICollection<Claim> claims, CancellationToken cancellationToken);
	public Task<GetPostByIdApiResponse> GetByIdAsync(GetPostByIdApiRequest request, CancellationToken cancellationToken);
	public Task<GetPostByIdApiResponse> GetByIdAsync(GetPostByIdApiRequest request, ICollection<Claim> claims, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetByIdStatusCodeAsync(GetPostByIdApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetByIdStatusCodeAsync(GetPostByIdApiRequest request, ICollection<Claim> claims, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> AddProblemDetailsAsync(AddPostApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> AddProblemDetailsAsync(AddPostApiRequest request, ICollection<Claim> claims, CancellationToken cancellationToken);
	public Task<AddPostApiResponse> AddAsync(AddPostApiRequest request, CancellationToken cancellationToken);
	public Task<AddPostApiResponse> AddAsync(AddPostApiRequest request, ICollection<Claim> claims, CancellationToken cancellationToken);
	public Task<HttpStatusCode> AddStatusCodeAsync(AddPostApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> AddStatusCodeAsync(AddPostApiRequest request, ICollection<Claim> claims, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> UpdateProblemDetailsAsync(UpdatePostApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> UpdateProblemDetailsAsync(UpdatePostApiRequest request, ICollection<Claim> claims, CancellationToken cancellationToken);
	public Task<UpdatePostApiResponse> UpdateAsync(UpdatePostApiRequest request, CancellationToken cancellationToken);
	public Task<UpdatePostApiResponse> UpdateAsync(UpdatePostApiRequest request, ICollection<Claim> claims, CancellationToken cancellationToken);
	public Task<HttpStatusCode> UpdateStatusCodeAsync(UpdatePostApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> UpdateStatusCodeAsync(UpdatePostApiRequest request, ICollection<Claim> claims, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> DeleteProblemDetailsAsync(DeletePostApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> DeleteProblemDetailsAsync(DeletePostApiRequest request, ICollection<Claim> claims, CancellationToken cancellationToken);
	public Task DeleteAsync(DeletePostApiRequest request, CancellationToken cancellationToken);
	public Task DeleteAsync(DeletePostApiRequest request, ICollection<Claim> claims, CancellationToken cancellationToken);
	public Task<HttpStatusCode> DeleteStatusCodeAsync(DeletePostApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> DeleteStatusCodeAsync(DeletePostApiRequest request, ICollection<Claim> claims, CancellationToken cancellationToken);
}
