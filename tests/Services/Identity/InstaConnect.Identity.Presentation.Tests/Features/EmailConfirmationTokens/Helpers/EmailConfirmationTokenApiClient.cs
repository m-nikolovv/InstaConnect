using System.Net;

using InstaConnect.Common.Presentation.Features.Exceptions.Models;
using InstaConnect.Common.Presentation.Tests.Features.Abstractions;
using InstaConnect.Identity.Presentation.Features.EmailConfirmationTokens.Models.Requests;
using InstaConnect.Identity.Presentation.Features.EmailConfirmationTokens.Utilities;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.EmailConfirmationTokens.Abstractions;

namespace InstaConnect.Identity.Presentation.Tests.Functional.Features.EmailConfirmationTokens.Helpers;

internal class EmailConfirmationTokenApiClient : IEmailConfirmationTokenApiClient
{
	private readonly IApiClient _apiClient;

	public EmailConfirmationTokenApiClient(IApiClient apiClient)
	{
		_apiClient = apiClient;
	}

	public async Task<ApplicationProblemDetails> AddProblemDetailsAsync(
		AddEmailConfirmationTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task AddAsync(
		AddEmailConfirmationTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		await AddResponseMessageAsync(request, cancellationToken);
	}

	public async Task<HttpStatusCode> AddStatusCodeAsync(
		AddEmailConfirmationTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}

	private async Task<HttpResponseMessage> AddResponseMessageAsync(
		AddEmailConfirmationTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = EmailConfirmationTokenRouteFactory.GetRoute(request);

		return await _apiClient
			.PostAsync(route, null, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> VerifyProblemDetailsAsync(
		VerifyEmailConfirmationTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await VerifyResponseMessageAsync(request, cancellationToken);

		return await _apiClient.GetProblemDetailsFromJsonAsync(response, cancellationToken);
	}

	public async Task VerifyAsync(
		VerifyEmailConfirmationTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		await VerifyResponseMessageAsync(request, cancellationToken);
	}

	public async Task<HttpStatusCode> VerifyStatusCodeAsync(
		VerifyEmailConfirmationTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await VerifyResponseMessageAsync(request, cancellationToken);

		return _apiClient.GetStatusCode(response);
	}
	private async Task<HttpResponseMessage> VerifyResponseMessageAsync(
		VerifyEmailConfirmationTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = EmailConfirmationTokenRouteFactory.GetRoute(request);

		return await _apiClient
			.PutAsync(route, null, cancellationToken);
	}
}
