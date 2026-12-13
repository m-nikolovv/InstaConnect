namespace InstaConnect.Posts.Tests.Features.PostCommentLikes.Utilities;

public static class PostCommentLikeReference
{
	extension(ICollection<PostCommentLike> postCommentLikes)
	{
		public ICollection<PostCommentLike> SetUser()
		{
			foreach (var postCommentLike in postCommentLikes)
			{
				postCommentLike.SetUser();
			}

			return postCommentLikes;
		}

		public ICollection<PostCommentLike> SetPostComment()
		{
			foreach (var postCommentLike in postCommentLikes)
			{
				postCommentLike.SetPostComment();
			}

			return postCommentLikes;
		}

		public PostCommentLike FirstNot(PostCommentLike postCommentLike)
		{
			return postCommentLikes.First(p => p.Id != postCommentLike.Id);
		}

		public PostCommentLike FirstByPostCommentAndNotUser(PostComment postComment, User user)
		{
			return postCommentLikes.First(p => p.Id.CommentId == postComment.Id && p.Id.UserId != user.Id);
		}

		public PostCommentLike FirstByUserAndNotPostComment(User user, PostComment postComment)
		{
			return postCommentLikes.First(p => p.Id.UserId == user.Id && p.Id.CommentId != postComment.Id);
		}
	}

	extension(PostCommentLike? postCommentLike)
	{
		public PostCommentLike? SetUser()
		{
			postCommentLike?.User?.AddPostCommentLike(postCommentLike);

			return postCommentLike;
		}

		public PostCommentLike? SetPostComment()
		{
			postCommentLike?.PostComment?.AddPostCommentLike(postCommentLike);
			postCommentLike?.PostComment?.SetUser().SetPost();

			return postCommentLike;
		}
	}
}
