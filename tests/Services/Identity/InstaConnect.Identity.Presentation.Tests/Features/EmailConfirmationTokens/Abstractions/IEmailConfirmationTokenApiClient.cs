using System.Net;

using InstaConnect.Common.Presentation.Features.Exceptions.Models;
using InstaConnect.Identity.Presentation.Features.EmailConfirmationTokens.Models.Requests;

namespace InstaConnect.Identity.Presentation.Tests.Functional.Features.EmailConfirmationTokens.Abstractions;

public interface IEmailConfirmationTokenApiClient
{
	public Task AddAsync(AddEmailConfirmationTokenApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> AddProblemDetailsAsync(AddEmailConfirmationTokenApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> AddStatusCodeAsync(AddEmailConfirmationTokenApiRequest request, CancellationToken cancellationToken);

	public Task VerifyAsync(VerifyEmailConfirmationTokenApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> VerifyProblemDetailsAsync(VerifyEmailConfirmationTokenApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> VerifyStatusCodeAsync(VerifyEmailConfirmationTokenApiRequest request, CancellationToken cancellationToken);
}
