using InstaConnect.Chats.Domain.Features.ChatMessages.Abstractions;
using InstaConnect.Chats.Presentation.Features.ChatMessages.Helpers;
using InstaConnect.Chats.Presentation.Features.ChatMessages.Helpers.Authorizations;
using InstaConnect.Chats.Presentation.Features.ChatMessages.Models.Options;
using InstaConnect.Chats.Presentation.Features.ChatMessages.Models.Requests;
using InstaConnect.Chats.Presentation.Features.ChatMessages.Models.Requirements;
using InstaConnect.Chats.Presentation.Features.ChatMessages.Utilities;
using InstaConnect.Common.Presentation.Features.Authorizations.Extensions;

namespace InstaConnect.Chats.Presentation.Features.ChatMessages.Extensions;

internal static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		internal IServiceCollection AddChatMessageServices()
		{
			serviceCollection.AddValidatedOptions<ChatMessageHubOptions>(ChatMessageHubOptions.SectionName);

			serviceCollection.AddScoped<IChatMessageNotificationService, ChatMessageNotificationService>();
			serviceCollection.AddAuthorizationHandler<ChatMessageOwnerAuthorizationHandler>();
			serviceCollection.AddAuthorizationBuilder()
				.AddRequirementPolicy(ChatMessageAuthorizationPolicies.Update, new ChatMessageUpdateRequirement(nameof(UpdateChatMessageApiRequest.ParticipantTwoId), nameof(UpdateChatMessageApiRequest.MessageId)))
				.AddRequirementPolicy(ChatMessageAuthorizationPolicies.Delete, new ChatMessageDeleteRequirement(nameof(DeleteCurrentChatMessageApiRequest.ParticipantTwoId), nameof(DeleteCurrentChatMessageApiRequest.MessageId)));

			return serviceCollection;
		}
	}
}
