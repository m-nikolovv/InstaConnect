using System.Net;

using InstaConnect.Chats.Presentation.Features.Chats.Models.Requests;
using InstaConnect.Chats.Presentation.Features.Chats.Models.Responses;
using InstaConnect.Chats.Presentation.Features.Chats.Utilities;
using InstaConnect.Chats.Presentation.Tests.Functional.Features.Chats.Abstractions;
using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Presentation.Features.Exceptions.Models;
using InstaConnect.Common.Presentation.Tests.Features.Extensions;

namespace InstaConnect.Chats.Presentation.Tests.Functional.Features.Chats.Helpers;

internal class ChatApiClient : IChatApiClient
{
	private readonly HttpClient _httpClient;

	public ChatApiClient(HttpClient httpClient)
	{
		_httpClient = httpClient;
	}

	public async Task<ApplicationProblemDetails> GetAllCurrentProblemDetailsAsync(
		GetAllCurrentChatsApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllCurrentResponseMessageAsync(request, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetAllCurrentProblemDetailsAsync(
		GetAllCurrentChatsApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllCurrentResponseMessageAsync(request, accessToken, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task<GetAllCurrentChatsApiResponse> GetAllCurrentAsync(
		GetAllCurrentChatsApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllCurrentResponseMessageAsync(request, cancellationToken);

		return await response.GetFromJsonAsync<GetAllCurrentChatsApiResponse>(cancellationToken);
	}

	public async Task<GetAllCurrentChatsApiResponse> GetAllCurrentAsync(
		GetAllCurrentChatsApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllCurrentResponseMessageAsync(request, accessToken, cancellationToken);

		return await response.GetFromJsonAsync<GetAllCurrentChatsApiResponse>(cancellationToken);
	}

	public async Task<HttpStatusCode> GetAllCurrentStatusCodeAsync(
		GetAllCurrentChatsApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetAllCurrentResponseMessageAsync(request, cancellationToken);

		return response.GetStatusCode();
	}

	public async Task<HttpStatusCode> GetAllCurrentStatusCodeAsync(
		GetAllCurrentChatsApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetAllCurrentResponseMessageAsync(request, accessToken, cancellationToken);

		return response.GetStatusCode();
	}

	private async Task<HttpResponseMessage> GetAllCurrentResponseMessageAsync(
		GetAllCurrentChatsApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = ChatRouteFactory.GetRoute(request);

		return await _httpClient
			.GetAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> GetAllCurrentResponseMessageAsync(
		GetAllCurrentChatsApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = ChatRouteFactory.GetRoute(request);

		return await _httpClient
			.WithAuthorization(accessToken)
			.GetAsync(route, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetCurrentByIdProblemDetailsAsync(
		GetCurrentChatByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetCurrentByIdResponseMessageAsync(request, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task<ApplicationProblemDetails> GetCurrentByIdProblemDetailsAsync(
		GetCurrentChatByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetCurrentByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task<GetCurrentChatByIdApiResponse> GetCurrentByIdAsync(
		GetCurrentChatByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetCurrentByIdResponseMessageAsync(request, cancellationToken);

		return await response.GetFromJsonAsync<GetCurrentChatByIdApiResponse>(cancellationToken);
	}

	public async Task<GetCurrentChatByIdApiResponse> GetCurrentByIdAsync(
		GetCurrentChatByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetCurrentByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return await response.GetFromJsonAsync<GetCurrentChatByIdApiResponse>(cancellationToken);
	}

	public async Task<HttpStatusCode> GetCurrentByIdStatusCodeAsync(
		GetCurrentChatByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await GetCurrentByIdResponseMessageAsync(request, cancellationToken);

		return response.GetStatusCode();
	}

	public async Task<HttpStatusCode> GetCurrentByIdStatusCodeAsync(
		GetCurrentChatByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await GetCurrentByIdResponseMessageAsync(request, accessToken, cancellationToken);

		return response.GetStatusCode();
	}

	private async Task<HttpResponseMessage> GetCurrentByIdResponseMessageAsync(
		GetCurrentChatByIdApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = ChatRouteFactory.GetRoute(request);

		return await _httpClient
			.GetAsync(route, cancellationToken);
	}

	private async Task<HttpResponseMessage> GetCurrentByIdResponseMessageAsync(
		GetCurrentChatByIdApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = ChatRouteFactory.GetRoute(request);

		return await _httpClient
			.WithAuthorization(accessToken)
			.GetAsync(route, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> AddProblemDetailsAsync(
		AddChatApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task<ApplicationProblemDetails> AddProblemDetailsAsync(
		AddChatApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, accessToken, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task<AddChatApiResponse> AddAsync(
		AddChatApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return await response.GetFromJsonAsync<AddChatApiResponse>(cancellationToken);
	}

	public async Task<AddChatApiResponse> AddAsync(
		AddChatApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, accessToken, cancellationToken);

		return await response.GetFromJsonAsync<AddChatApiResponse>(cancellationToken);
	}

	public async Task<HttpStatusCode> AddStatusCodeAsync(
		AddChatApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return response.GetStatusCode();
	}

	public async Task<HttpStatusCode> AddStatusCodeAsync(
		AddChatApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, accessToken, cancellationToken);

		return response.GetStatusCode();
	}

	private async Task<HttpResponseMessage> AddResponseMessageAsync(
		AddChatApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = ChatRouteFactory.GetRoute(request);

		return await _httpClient
			.PostAsJsonAsync(route, request.Body, cancellationToken);
	}

	private async Task<HttpResponseMessage> AddResponseMessageAsync(
		AddChatApiRequest request,
		AccessToken accessToken,
		CancellationToken cancellationToken)
	{
		var route = ChatRouteFactory.GetRoute(request);

		return await _httpClient
			.WithAuthorization(accessToken)
			.PostAsJsonAsync(route, request.Body, cancellationToken);
	}
}
