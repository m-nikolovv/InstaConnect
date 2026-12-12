using InstaConnect.Chats.Presentation.Features.Chats.Helpers;
using InstaConnect.Chats.Presentation.Features.Chats.Models.Options;

namespace InstaConnect.Chats.Presentation.Features.Chats.Extensions;

public static class WebApplicationExtensions
{
	extension(WebApplication application)
	{
		public WebApplication MapChatHub()
		{
			var options = application.Services.GetRequiredService<ChatHubOptions>();

			application.MapHub<ChatHub>(options.HubRoute);

			return application;
		}
	}
}
