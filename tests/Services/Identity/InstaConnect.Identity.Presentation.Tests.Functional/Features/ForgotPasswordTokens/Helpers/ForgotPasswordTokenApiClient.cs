using System.Net;

using InstaConnect.Common.Presentation.Features.Exceptions.Models;
using InstaConnect.Common.Presentation.Tests.Features.Extensions;
using InstaConnect.Identity.Presentation.Features.ForgotPasswordTokens.Models.Requests;
using InstaConnect.Identity.Presentation.Features.ForgotPasswordTokens.Utilities;
using InstaConnect.Identity.Presentation.Tests.Functional.Features.ForgotPasswordTokens.Abstractions;

namespace InstaConnect.Identity.Presentation.Tests.Functional.Features.ForgotPasswordTokens.Helpers;

internal class ForgotPasswordTokenApiClient : IForgotPasswordTokenApiClient
{
	private readonly HttpClient _httpClient;

	public ForgotPasswordTokenApiClient(HttpClient httpClient)
	{
		_httpClient = httpClient;
	}

	public async Task<ApplicationProblemDetails> AddProblemDetailsAsync(
		AddForgotPasswordTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task AddAsync(
		AddForgotPasswordTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		await AddResponseMessageAsync(request, cancellationToken);
	}

	public async Task<HttpStatusCode> AddStatusCodeAsync(
		AddForgotPasswordTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await AddResponseMessageAsync(request, cancellationToken);

		return response.GetStatusCode();
	}

	private async Task<HttpResponseMessage> AddResponseMessageAsync(
		AddForgotPasswordTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = ForgotPasswordTokenRouteFactory.GetRoute(request);

		return await _httpClient
			.PostAsync(route, null, cancellationToken);
	}

	public async Task<ApplicationProblemDetails> VerifyProblemDetailsAsync(
		VerifyForgotPasswordTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await VerifyResponseMessageAsync(request, cancellationToken);

		return await response.GetProblemDetailsFromJsonAsync(cancellationToken);
	}

	public async Task VerifyAsync(
		VerifyForgotPasswordTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		await VerifyResponseMessageAsync(request, cancellationToken);
	}

	public async Task<HttpStatusCode> VerifyStatusCodeAsync(
		VerifyForgotPasswordTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var response = await VerifyResponseMessageAsync(request, cancellationToken);

		return response.GetStatusCode();
	}
	private async Task<HttpResponseMessage> VerifyResponseMessageAsync(
		VerifyForgotPasswordTokenApiRequest request,
		CancellationToken cancellationToken)
	{
		var route = ForgotPasswordTokenRouteFactory.GetRoute(request);

		return await _httpClient
			.PutAsJsonAsync(route, request.Body, cancellationToken);
	}
}
