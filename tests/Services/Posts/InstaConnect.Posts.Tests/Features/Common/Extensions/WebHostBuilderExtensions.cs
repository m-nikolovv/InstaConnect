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
				PostHubOptions.SectionName.ToSectionKey(nameof(PostHubOptions.HubRoute)),
				PostsMockValues.PostHubRoute);
		}

		public void UpdatePostLikeConfiguration()
		{
			webHostBuilder.UseSetting(
				PostLikeHubOptions.SectionName.ToSectionKey(nameof(PostLikeHubOptions.HubRoute)),
				PostsMockValues.PostLikeHubRoute);
		}

		public void UpdatePostCommentConfiguration()
		{
			webHostBuilder.UseSetting(
				PostCommentHubOptions.SectionName.ToSectionKey(nameof(PostCommentHubOptions.HubRoute)),
				PostsMockValues.PostCommentHubRoute);
		}

		public void UpdatePostCommentLikeConfiguration()
		{
			webHostBuilder.UseSetting(
				PostCommentLikeHubOptions.SectionName.ToSectionKey(nameof(PostCommentLikeHubOptions.HubRoute)),
				PostsMockValues.PostCommentLikeHubRoute);
		}
	}
}
