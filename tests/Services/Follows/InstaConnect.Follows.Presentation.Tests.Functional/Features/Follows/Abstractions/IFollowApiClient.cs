using System.Net;

using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Presentation.Features.Exceptions.Models;
using InstaConnect.Follows.Presentation.Features.Follows.Models.Responses;

namespace InstaConnect.Follows.Presentation.Tests.Functional.Features.Follows.Abstractions;

public interface IFollowApiClient
{
	public Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(GetAllFollowsApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(GetAllFollowsApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<GetAllFollowsApiResponse> GetAllAsync(GetAllFollowsApiRequest request, CancellationToken cancellationToken);
	public Task<GetAllFollowsApiResponse> GetAllAsync(GetAllFollowsApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetAllStatusCodeAsync(GetAllFollowsApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetAllStatusCodeAsync(GetAllFollowsApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);

	public Task<ApplicationProblemDetails> GetAllForFollowingProblemDetailsAsync(GetAllFollowsForFollowingApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetAllForFollowingProblemDetailsAsync(GetAllFollowsForFollowingApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<GetAllFollowsForFollowingApiResponse> GetAllForFollowingAsync(GetAllFollowsForFollowingApiRequest request, CancellationToken cancellationToken);
	public Task<GetAllFollowsForFollowingApiResponse> GetAllForFollowingAsync(GetAllFollowsForFollowingApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetAllForFollowingStatusCodeAsync(GetAllFollowsForFollowingApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetAllForFollowingStatusCodeAsync(GetAllFollowsForFollowingApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);

	public Task<ApplicationProblemDetails> GetByIdProblemDetailsAsync(GetFollowByIdApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetByIdProblemDetailsAsync(GetFollowByIdApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<GetFollowByIdApiResponse> GetByIdAsync(GetFollowByIdApiRequest request, CancellationToken cancellationToken);
	public Task<GetFollowByIdApiResponse> GetByIdAsync(GetFollowByIdApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetByIdStatusCodeAsync(GetFollowByIdApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetByIdStatusCodeAsync(GetFollowByIdApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);

	public Task<ApplicationProblemDetails> AddProblemDetailsAsync(AddFollowApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> AddProblemDetailsAsync(AddFollowApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<AddFollowApiResponse> AddAsync(AddFollowApiRequest request, CancellationToken cancellationToken);
	public Task<AddFollowApiResponse> AddAsync(AddFollowApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> AddStatusCodeAsync(AddFollowApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> AddStatusCodeAsync(AddFollowApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);

	public Task<ApplicationProblemDetails> DeleteCurrentProblemDetailsAsync(DeleteCurrentFollowApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> DeleteCurrentProblemDetailsAsync(DeleteCurrentFollowApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task DeleteCurrentAsync(DeleteCurrentFollowApiRequest request, CancellationToken cancellationToken);
	public Task DeleteCurrentAsync(DeleteCurrentFollowApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> DeleteCurrentStatusCodeAsync(DeleteCurrentFollowApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> DeleteCurrentStatusCodeAsync(DeleteCurrentFollowApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
}
