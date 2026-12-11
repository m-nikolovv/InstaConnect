using System.Net;

using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Presentation.Features.Exceptions.Models;
using InstaConnect.Identity.Presentation.Features.UserClaims.Models.Requests;
using InstaConnect.Identity.Presentation.Features.UserClaims.Models.Responses;

namespace InstaConnect.Identity.Presentation.Tests.Functional.Features.UserClaims.Abstractions;

public interface IUserClaimApiClient
{
	public Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(GetAllUserClaimsApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(GetAllUserClaimsApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<GetAllUserClaimsApiResponse> GetAllAsync(GetAllUserClaimsApiRequest request, CancellationToken cancellationToken);
	public Task<GetAllUserClaimsApiResponse> GetAllAsync(GetAllUserClaimsApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetAllStatusCodeAsync(GetAllUserClaimsApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetAllStatusCodeAsync(GetAllUserClaimsApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);

	public Task<ApplicationProblemDetails> AddProblemDetailsAsync(AddUserClaimApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> AddProblemDetailsAsync(AddUserClaimApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<AddUserClaimApiResponse> AddAsync(AddUserClaimApiRequest request, CancellationToken cancellationToken);
	public Task<AddUserClaimApiResponse> AddAsync(AddUserClaimApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> AddStatusCodeAsync(AddUserClaimApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> AddStatusCodeAsync(AddUserClaimApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);

	public Task<ApplicationProblemDetails> DeleteProblemDetailsAsync(DeleteUserClaimApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> DeleteProblemDetailsAsync(DeleteUserClaimApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task DeleteAsync(DeleteUserClaimApiRequest request, CancellationToken cancellationToken);
	public Task DeleteAsync(DeleteUserClaimApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> DeleteStatusCodeAsync(DeleteUserClaimApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> DeleteStatusCodeAsync(DeleteUserClaimApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
}
