using InstaConnect.Posts.Presentation.Features.PostCommentLikes.Models.Options;
using InstaConnect.Posts.Presentation.Features.PostComments.Models.Options;
using InstaConnect.Posts.Presentation.Features.PostLikes.Models.Options;
using InstaConnect.Posts.Presentation.Features.Posts.Models.Options;

using Microsoft.AspNetCore.Hosting;

namespace InstaConnect.Posts.Tests.Features.Common.Extensions;

public static class WebHostBuilderExtensions
{
	extension(IWebHostBuilder webHostBuilder)
	{
		public void UpdatePostConfiguration()
		{
			webHostBuilder.UseSetting(
				PostOptions.SectionName.ToSectionKey(nameof(PostOptions.HubRoute)),
				PostsMockValues.PostHubRoute);
		}

		public void UpdatePostLikeConfiguration()
		{
			webHostBuilder.UseSetting(
				PostLikeOptions.SectionName.ToSectionKey(nameof(PostLikeOptions.HubRoute)),
				PostsMockValues.PostLikeHubRoute);
		}

		public void UpdatePostCommentConfiguration()
		{
			webHostBuilder.UseSetting(
				PostCommentOptions.SectionName.ToSectionKey(nameof(PostCommentOptions.HubRoute)),
				PostsMockValues.PostCommentHubRoute);
		}

		public void UpdatePostCommentLikeConfiguration()
		{
			webHostBuilder.UseSetting(
				PostCommentLikeOptions.SectionName.ToSectionKey(nameof(PostCommentLikeOptions.HubRoute)),
				PostsMockValues.PostCommentLikeHubRoute);
		}
	}
}
