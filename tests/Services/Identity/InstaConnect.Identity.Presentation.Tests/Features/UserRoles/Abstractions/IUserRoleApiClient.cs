using System.Net;

using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Presentation.Features.Exceptions.Models;
using InstaConnect.Identity.Presentation.Features.UserRoles.Models.Requests;
using InstaConnect.Identity.Presentation.Features.UserRoles.Models.Responses;

namespace InstaConnect.Identity.Presentation.Tests.Functional.Features.UserRoles.Abstractions;

public interface IUserRoleApiClient
{
	public Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(GetAllUserRolesApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(GetAllUserRolesApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<GetAllUserRolesApiResponse> GetAllAsync(GetAllUserRolesApiRequest request, CancellationToken cancellationToken);
	public Task<GetAllUserRolesApiResponse> GetAllAsync(GetAllUserRolesApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetAllStatusCodeAsync(GetAllUserRolesApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetAllStatusCodeAsync(GetAllUserRolesApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);

	public Task<ApplicationProblemDetails> AddProblemDetailsAsync(AddUserRoleApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> AddProblemDetailsAsync(AddUserRoleApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<AddUserRoleApiResponse> AddAsync(AddUserRoleApiRequest request, CancellationToken cancellationToken);
	public Task<AddUserRoleApiResponse> AddAsync(AddUserRoleApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> AddStatusCodeAsync(AddUserRoleApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> AddStatusCodeAsync(AddUserRoleApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);

	public Task<ApplicationProblemDetails> DeleteProblemDetailsAsync(DeleteUserRoleApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> DeleteProblemDetailsAsync(DeleteUserRoleApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task DeleteAsync(DeleteUserRoleApiRequest request, CancellationToken cancellationToken);
	public Task DeleteAsync(DeleteUserRoleApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> DeleteStatusCodeAsync(DeleteUserRoleApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> DeleteStatusCodeAsync(DeleteUserRoleApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
}
