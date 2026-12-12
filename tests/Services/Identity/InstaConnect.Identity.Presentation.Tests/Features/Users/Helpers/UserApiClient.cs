using System.Net;

using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Presentation.Features.Exceptions.Models;
using InstaConnect.Common.Presentation.Tests.Features.Abstractions;
using InstaConnect.Identity.Presentation.Features.Users.Models.Responses;
using InstaConnect.Identity.Presentation.Features.Users.Utilities;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.Users.Abstractions;

namespace InstaConnect.Identity.Presentation.Tests.Functional.Features.Users.Helpers;

internal class UserApiClient : IUserApiClient
{
	private readonly IApiClient _apiClient;

	public UserApiClient(IApiClient apiClient)
	{
		_apiClient = apiClient;
	}

	public async Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(
		GetAllUsersApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetAllProblemDetailsAsync(
		GetAllUsersApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<GetAllUsersApiResponse> GetAllAsync(
		GetAllUsersApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetAllUsersApiResponse>(response, cancellationToken);
	}

	public async Task<GetAllUsersApiResponse> GetAllAsync(
		GetAllUsersApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetAllUsersApiResponse>(response, cancellationToken);
	}

	public async Task<HttpStatusCode> GetAllStatusCodeAsync(
		GetAllUsersApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> GetAllStatusCodeAsync(
		GetAllUsersApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> GetAllResponseMessageAsync(
		GetAllUsersApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = UserRouteFactory.GetRoute(request);

		return await _apiClient
			.GetAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> GetAllResponseMessageAsync(
		GetAllUsersApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = UserRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.GetAsync(route, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetByIdProblemDetailsAsync(
		GetUserByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetByIdProblemDetailsAsync(
		GetUserByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<GetUserByIdApiResponse> GetByIdAsync(
		GetUserByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetUserByIdApiResponse>(response, cancellationToken);
	}

	public async Task<GetUserByIdApiResponse> GetByIdAsync(
		GetUserByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetUserByIdApiResponse>(response, cancellationToken);
	}

	public async Task<HttpStatusCode> GetByIdStatusCodeAsync(
		GetUserByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> GetByIdStatusCodeAsync(
		GetUserByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> GetByIdResponseMessageAsync(
		GetUserByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = UserRouteFactory.GetRoute(request);

		return await _apiClient
			.GetAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> GetByIdResponseMessageAsync(
		GetUserByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = UserRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.GetAsync(route, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetCurrentByIdProblemDetailsAsync(
		GetCurrentUserByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetCurrentByIdResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetCurrentByIdProblemDetailsAsync(
		GetCurrentUserByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetCurrentByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<GetCurrentUserByIdApiResponse> GetCurrentByIdAsync(
		GetCurrentUserByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetCurrentByIdResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetCurrentUserByIdApiResponse>(response, cancellationToken);
	}

	public async Task<GetCurrentUserByIdApiResponse> GetCurrentByIdAsync(
		GetCurrentUserByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetCurrentByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetCurrentUserByIdApiResponse>(response, cancellationToken);
	}

	public async Task<HttpStatusCode> GetCurrentByIdStatusCodeAsync(
		GetCurrentUserByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetCurrentByIdResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> GetCurrentByIdStatusCodeAsync(
		GetCurrentUserByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetCurrentByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> GetCurrentByIdResponseMessageAsync(
		GetCurrentUserByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = UserRouteFactory.GetRoute(request);

		return await _apiClient
			.GetAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> GetCurrentByIdResponseMessageAsync(
		GetCurrentUserByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = UserRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.GetAsync(route, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetDetailsByIdProblemDetailsAsync(
		GetUserDetailsByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetDetailsByIdResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetDetailsByIdProblemDetailsAsync(
		GetUserDetailsByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetDetailsByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<GetUserDetailsByIdApiResponse> GetDetailsByIdAsync(
		GetUserDetailsByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetDetailsByIdResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetUserDetailsByIdApiResponse>(response, cancellationToken);
	}

	public async Task<GetUserDetailsByIdApiResponse> GetDetailsByIdAsync(
		GetUserDetailsByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetDetailsByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetUserDetailsByIdApiResponse>(response, cancellationToken);
	}

	public async Task<HttpStatusCode> GetDetailsByIdStatusCodeAsync(
		GetUserDetailsByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetDetailsByIdResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> GetDetailsByIdStatusCodeAsync(
		GetUserDetailsByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetDetailsByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> GetDetailsByIdResponseMessageAsync(
		GetUserDetailsByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = UserRouteFactory.GetRoute(request);

		return await _apiClient
			.GetAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> GetDetailsByIdResponseMessageAsync(
		GetUserDetailsByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = UserRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.GetAsync(route, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetCurrentDetailsByIdProblemDetailsAsync(
		GetCurrentUserDetailsByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetCurrentDetailsByIdResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetCurrentDetailsByIdProblemDetailsAsync(
		GetCurrentUserDetailsByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetCurrentDetailsByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<GetCurrentUserDetailsByIdApiResponse> GetCurrentDetailsByIdAsync(
		GetCurrentUserDetailsByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetCurrentDetailsByIdResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetCurrentUserDetailsByIdApiResponse>(response, cancellationToken);
	}

	public async Task<GetCurrentUserDetailsByIdApiResponse> GetCurrentDetailsByIdAsync(
		GetCurrentUserDetailsByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetCurrentDetailsByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetFromJsonAsync<GetCurrentUserDetailsByIdApiResponse>(response, cancellationToken);
	}

	public async Task<HttpStatusCode> GetCurrentDetailsByIdStatusCodeAsync(
		GetCurrentUserDetailsByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetCurrentDetailsByIdResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> GetCurrentDetailsByIdStatusCodeAsync(
		GetCurrentUserDetailsByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetCurrentDetailsByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> GetCurrentDetailsByIdResponseMessageAsync(
		GetCurrentUserDetailsByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = UserRouteFactory.GetRoute(request);

		return await _apiClient
			.GetAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> GetCurrentDetailsByIdResponseMessageAsync(
		GetCurrentUserDetailsByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = UserRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.GetAsync(route, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> AddProblemDetailsAsync(
		AddUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> AddProblemDetailsAsync(
		AddUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<AddUserApiResponse> AddAsync(
		AddUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<AddUserApiResponse>(response, cancellationToken);
	}

	public async Task<AddUserApiResponse> AddAsync(
		AddUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetFromJsonAsync<AddUserApiResponse>(response, cancellationToken);
	}

	public async Task<HttpStatusCode> AddStatusCodeAsync(
		AddUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> AddStatusCodeAsync(
		AddUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> AddResponseMessageAsync(
		AddUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = UserRouteFactory.GetRoute(request);

		return await _apiClient
			.PostAsync(route, request.Form.GetContent(), cancellationToken);
	}

	private async Task<HttpResponseMessage> AddResponseMessageAsync(
		AddUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = UserRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.PostAsync(route, request.Form.GetContent(), cancellationToken);
	}

	public async Task<ApplicationProblemDetails> UpdateProblemDetailsAsync(
		UpdateUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await UpdateResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> UpdateProblemDetailsAsync(
		UpdateUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await UpdateResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<UpdateUserApiResponse> UpdateAsync(
		UpdateUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await UpdateResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetFromJsonAsync<UpdateUserApiResponse>(response, cancellationToken);
	}

	public async Task<UpdateUserApiResponse> UpdateAsync(
		UpdateUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await UpdateResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetFromJsonAsync<UpdateUserApiResponse>(response, cancellationToken);
	}

	public async Task<HttpStatusCode> UpdateStatusCodeAsync(
		UpdateUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await UpdateResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> UpdateStatusCodeAsync(
		UpdateUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await UpdateResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> UpdateResponseMessageAsync(
		UpdateUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = UserRouteFactory.GetRoute(request);

		return await _apiClient
			.PutAsync(route, request.Form.GetContent(), cancellationToken);
	}

	private async Task<HttpResponseMessage> UpdateResponseMessageAsync(
		UpdateUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = UserRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.PutAsync(route, request.Form.GetContent(), cancellationToken);
	}

	public async Task<ApplicationProblemDetails> DeleteProblemDetailsAsync(
		DeleteUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await DeleteResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> DeleteProblemDetailsAsync(
		DeleteUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await DeleteResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task DeleteAsync(
		DeleteUserApiRequest request,
		CancellationToken cancellationToken)
	{
		await DeleteResponseMessageAsync(request, cancellationToken);
	}

	public async Task DeleteAsync(
		DeleteUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		await DeleteResponseMessageAsync(request, accessToken, cancellationToken);
	}

	public async Task<HttpStatusCode> DeleteStatusCodeAsync(
		DeleteUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await DeleteResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> DeleteStatusCodeAsync(
		DeleteUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await DeleteResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> DeleteResponseMessageAsync(
		DeleteUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = UserRouteFactory.GetRoute(request);

		return await _apiClient
			.DeleteAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> DeleteResponseMessageAsync(
		DeleteUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = UserRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.DeleteAsync(route, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> DeleteCurrentProblemDetailsAsync(
		DeleteCurrentUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await DeleteCurrentResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> DeleteCurrentProblemDetailsAsync(
		DeleteCurrentUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await DeleteCurrentResponseMessageAsync(request, accessToken, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task DeleteCurrentAsync(
		DeleteCurrentUserApiRequest request,
		CancellationToken cancellationToken)
	{
		await DeleteCurrentResponseMessageAsync(request, cancellationToken);
	}

	public async Task DeleteCurrentAsync(
		DeleteCurrentUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		await DeleteCurrentResponseMessageAsync(request, accessToken, cancellationToken);
	}

	public async Task<HttpStatusCode> DeleteCurrentStatusCodeAsync(
		DeleteCurrentUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await DeleteCurrentResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	public async Task<HttpStatusCode> DeleteCurrentStatusCodeAsync(
		DeleteCurrentUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await DeleteCurrentResponseMessageAsync(request, accessToken, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> DeleteCurrentResponseMessageAsync(
		DeleteCurrentUserApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = UserRouteFactory.GetRoute(request);

		return await _apiClient
			.DeleteAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> DeleteCurrentResponseMessageAsync(
		DeleteCurrentUserApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = UserRouteFactory.GetRoute(request);

		return await _apiClient
			.WithAuthorization(accessToken)
			.DeleteAsync(route, cancellationToken);
	}
}
