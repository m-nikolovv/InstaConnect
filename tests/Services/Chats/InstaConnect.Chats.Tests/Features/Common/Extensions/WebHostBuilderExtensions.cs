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
				ChatOptions.SectionName.ToSectionKey(nameof(ChatOptions.HubRoute)),
				ChatsMockValues.ChatHubRoute);
		}

		public void UpdateChatMessageConfiguration()
		{
			webHostBuilder.UseSetting(
				ChatMessageOptions.SectionName.ToSectionKey(nameof(ChatMessageOptions.HubRoute)),
				ChatsMockValues.ChatMessageHubRoute);
		}
	}
}
