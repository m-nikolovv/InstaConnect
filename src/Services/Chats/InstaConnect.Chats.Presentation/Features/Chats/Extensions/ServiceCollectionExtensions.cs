using InstaConnect.Chats.Domain.Features.Chats.Abstractions;
using InstaConnect.Chats.Presentation.Features.Chats.Helpers;
using InstaConnect.Chats.Presentation.Features.Chats.Models.Options;

namespace InstaConnect.Chats.Presentation.Features.Chats.Extensions;

internal static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		internal IServiceCollection AddChatServices()
		{
			serviceCollection.AddValidatedOptions<ChatHubOptions>(ChatHubOptions.SectionName);

			serviceCollection.AddScoped<IChatNotificationService, ChatNotificationService>();

			return serviceCollection;
		}
	}
}
