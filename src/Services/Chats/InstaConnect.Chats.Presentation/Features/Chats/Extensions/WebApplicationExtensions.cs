using InstaConnect.Chats.Presentation.Features.Chats.Helpers;
using InstaConnect.Chats.Presentation.Features.Chats.Utilities;

namespace InstaConnect.Chats.Presentation.Features.Chats.Extensions;

public static class WebApplicationExtensions
{
	extension(WebApplication application)
	{
		public WebApplication MapChatHub()
		{
			application.MapHub<ChatHub>(ChatRoutes.Hub);

			return application;
		}
	}
}
