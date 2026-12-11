using System.Net;

using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Presentation.Features.Exceptions.Models;
using InstaConnect.Identity.Presentation.Features.Users.Models.Responses;

namespace InstaConnect.Identity.Presentation.Tests.Functional.Features.Users.Abstractions;

public interface IUserApiClient
{
	public Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(GetAllUsersApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(GetAllUsersApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<GetAllUsersApiResponse> GetAllAsync(GetAllUsersApiRequest request, CancellationToken cancellationToken);
	public Task<GetAllUsersApiResponse> GetAllAsync(GetAllUsersApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetAllStatusCodeAsync(GetAllUsersApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetAllStatusCodeAsync(GetAllUsersApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);

	public Task<ApplicationProblemDetails> GetByIdProblemDetailsAsync(GetUserByIdApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetByIdProblemDetailsAsync(GetUserByIdApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<GetUserByIdApiResponse> GetByIdAsync(GetUserByIdApiRequest request, CancellationToken cancellationToken);
	public Task<GetUserByIdApiResponse> GetByIdAsync(GetUserByIdApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetByIdStatusCodeAsync(GetUserByIdApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetByIdStatusCodeAsync(GetUserByIdApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);

	public Task<ApplicationProblemDetails> GetCurrentByIdProblemDetailsAsync(GetCurrentUserByIdApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetCurrentByIdProblemDetailsAsync(GetCurrentUserByIdApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<GetCurrentUserByIdApiResponse> GetCurrentByIdAsync(GetCurrentUserByIdApiRequest request, CancellationToken cancellationToken);
	public Task<GetCurrentUserByIdApiResponse> GetCurrentByIdAsync(GetCurrentUserByIdApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetCurrentByIdStatusCodeAsync(GetCurrentUserByIdApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetCurrentByIdStatusCodeAsync(GetCurrentUserByIdApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);

	public Task<ApplicationProblemDetails> GetDetailsByIdProblemDetailsAsync(GetUserDetailsByIdApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetDetailsByIdProblemDetailsAsync(GetUserDetailsByIdApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<GetUserDetailsByIdApiResponse> GetDetailsByIdAsync(GetUserDetailsByIdApiRequest request, CancellationToken cancellationToken);
	public Task<GetUserDetailsByIdApiResponse> GetDetailsByIdAsync(GetUserDetailsByIdApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetDetailsByIdStatusCodeAsync(GetUserDetailsByIdApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetDetailsByIdStatusCodeAsync(GetUserDetailsByIdApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);

	public Task<ApplicationProblemDetails> GetCurrentDetailsByIdProblemDetailsAsync(GetCurrentUserDetailsByIdApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetCurrentDetailsByIdProblemDetailsAsync(GetCurrentUserDetailsByIdApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<GetCurrentUserDetailsByIdApiResponse> GetCurrentDetailsByIdAsync(GetCurrentUserDetailsByIdApiRequest request, CancellationToken cancellationToken);
	public Task<GetCurrentUserDetailsByIdApiResponse> GetCurrentDetailsByIdAsync(GetCurrentUserDetailsByIdApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetCurrentDetailsByIdStatusCodeAsync(GetCurrentUserDetailsByIdApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetCurrentDetailsByIdStatusCodeAsync(GetCurrentUserDetailsByIdApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);

	public Task<ApplicationProblemDetails> AddProblemDetailsAsync(AddUserApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> AddProblemDetailsAsync(AddUserApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<AddUserApiResponse> AddAsync(AddUserApiRequest request, CancellationToken cancellationToken);
	public Task<AddUserApiResponse> AddAsync(AddUserApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> AddStatusCodeAsync(AddUserApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> AddStatusCodeAsync(AddUserApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);

	public Task<ApplicationProblemDetails> UpdateCurrentProblemDetailsAsync(UpdateCurrentUserApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> UpdateCurrentProblemDetailsAsync(UpdateCurrentUserApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<UpdateCurrentUserApiResponse> UpdateCurrentAsync(UpdateCurrentUserApiRequest request, CancellationToken cancellationToken);
	public Task<UpdateCurrentUserApiResponse> UpdateCurrentAsync(UpdateCurrentUserApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> UpdateCurrentStatusCodeAsync(UpdateCurrentUserApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> UpdateCurrentStatusCodeAsync(UpdateCurrentUserApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);

	public Task<ApplicationProblemDetails> DeleteProblemDetailsAsync(DeleteUserApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> DeleteProblemDetailsAsync(DeleteUserApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task DeleteAsync(DeleteUserApiRequest request, CancellationToken cancellationToken);
	public Task DeleteAsync(DeleteUserApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> DeleteStatusCodeAsync(DeleteUserApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> DeleteStatusCodeAsync(DeleteUserApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);

	public Task<ApplicationProblemDetails> DeleteCurrentProblemDetailsAsync(DeleteCurrentUserApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> DeleteCurrentProblemDetailsAsync(DeleteCurrentUserApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task DeleteCurrentAsync(DeleteCurrentUserApiRequest request, CancellationToken cancellationToken);
	public Task DeleteCurrentAsync(DeleteCurrentUserApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> DeleteCurrentStatusCodeAsync(DeleteCurrentUserApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> DeleteCurrentStatusCodeAsync(DeleteCurrentUserApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
}
