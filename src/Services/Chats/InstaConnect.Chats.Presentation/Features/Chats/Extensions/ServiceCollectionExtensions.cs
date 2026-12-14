using InstaConnect.Chats.Domain.Features.Chats.Abstractions;
using InstaConnect.Chats.Presentation.Features.Chats.Helpers;

namespace InstaConnect.Chats.Presentation.Features.Chats.Extensions;

internal static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		internal IServiceCollection AddChatServices()
		{
			serviceCollection.AddScoped<IChatNotificationService, ChatNotificationService>();

			return serviceCollection;
		}
	}
}
