using System.Net;

using InstaConnect.Chats.Presentation.Features.Chats.Models.Requests;
using InstaConnect.Chats.Presentation.Features.Chats.Models.Responses;
using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Presentation.Features.Exceptions.Models;

namespace InstaConnect.Chats.Presentation.Tests.Functional.Features.Chats.Abstractions;

public interface IChatApiClient
{
	public Task<ApplicationProblemDetails> GetAllCurrentProblemDetailsAsync(GetAllCurrentChatsApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetAllCurrentProblemDetailsAsync(GetAllCurrentChatsApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<GetAllCurrentChatsApiResponse> GetAllCurrentAsync(GetAllCurrentChatsApiRequest request, CancellationToken cancellationToken);
	public Task<GetAllCurrentChatsApiResponse> GetAllCurrentAsync(GetAllCurrentChatsApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetAllCurrentStatusCodeAsync(GetAllCurrentChatsApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetAllCurrentStatusCodeAsync(GetAllCurrentChatsApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);

	public Task<ApplicationProblemDetails> GetCurrentByIdProblemDetailsAsync(GetCurrentChatByIdApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> GetCurrentByIdProblemDetailsAsync(GetCurrentChatByIdApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<GetCurrentChatByIdApiResponse> GetCurrentByIdAsync(GetCurrentChatByIdApiRequest request, CancellationToken cancellationToken);
	public Task<GetCurrentChatByIdApiResponse> GetCurrentByIdAsync(GetCurrentChatByIdApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetCurrentByIdStatusCodeAsync(GetCurrentChatByIdApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> GetCurrentByIdStatusCodeAsync(GetCurrentChatByIdApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);

	public Task<ApplicationProblemDetails> AddProblemDetailsAsync(AddChatApiRequest request, CancellationToken cancellationToken);
	public Task<ApplicationProblemDetails> AddProblemDetailsAsync(AddChatApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<AddChatApiResponse> AddAsync(AddChatApiRequest request, CancellationToken cancellationToken);
	public Task<AddChatApiResponse> AddAsync(AddChatApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
	public Task<HttpStatusCode> AddStatusCodeAsync(AddChatApiRequest request, CancellationToken cancellationToken);
	public Task<HttpStatusCode> AddStatusCodeAsync(AddChatApiRequest request, AccessToken accessToken, CancellationToken cancellationToken);
}
