using InstaConnect.Posts.Events.Features.PostCommentLikes;

namespace InstaConnect.Posts.Domain.Tests.Features.PostCommentLikes.Utilities;

public static class PostCommentLikeDomainMatcher
{
	extension(AddPostCommentLikeCommand command)
	{
		public PostCommentLike IsPostCommentLike()
		{
			return Matcher.Is<PostCommentLike>(p => p.Matches(command));
		}

		public PostCommentLikeAddedEventRequest IsPostCommentLikeAddedEventRequest(PostCommentLike postCommentLike)
		{
			return Matcher.Is<PostCommentLikeAddedEventRequest>(p => p.Matches(command, postCommentLike));
		}

		public PostCommentLikeAddedNotificationRequest IsPostCommentLikeAddedNotificationRequest(PostCommentLike postCommentLike)
		{
			return Matcher.Is<PostCommentLikeAddedNotificationRequest>(p => p.Matches(command, postCommentLike));
		}
	}

	extension(DeletePostCommentLikeCommand command)
	{
		public PostCommentLike IsPostCommentLike()
		{
			return Matcher.Is<PostCommentLike>(p => p.Matches(command));
		}

		public PostCommentLikeDeletedEventRequest IsPostCommentLikeDeletedEventRequest(PostCommentLike postCommentLike)
		{
			return Matcher.Is<PostCommentLikeDeletedEventRequest>(p => p.Matches(command, postCommentLike));
		}

		public PostCommentLikeDeletedNotificationRequest IsPostCommentLikeDeletedNotificationRequest(PostCommentLike postCommentLike)
		{
			return Matcher.Is<PostCommentLikeDeletedNotificationRequest>(p => p.Matches(command, postCommentLike));
		}
	}
}
