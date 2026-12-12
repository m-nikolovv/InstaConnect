using InstaConnect.Chats.Presentation.Features.ChatMessages.Models.Options;
using InstaConnect.Chats.Presentation.Features.Chats.Models.Options;

using Microsoft.AspNetCore.Hosting;

namespace InstaConnect.Chats.Tests.Features.Common.Extensions;

public static class WebHostBuilderExtensions
{
	extension(IWebHostBuilder webHostBuilder)
	{
		public void UpdateChatConfiguration()
		{
			webHostBuilder.UseSetting(
				ChatHubOptions.SectionName.ToSectionKey(nameof(ChatHubOptions.HubRoute)),
				ChatsMockValues.ChatHubRoute);
		}

		public void UpdateChatMessageConfiguration()
		{
			webHostBuilder.UseSetting(
				ChatMessageHubOptions.SectionName.ToSectionKey(nameof(ChatMessageHubOptions.HubRoute)),
				ChatsMockValues.ChatMessageHubRoute);
		}
	}
}
