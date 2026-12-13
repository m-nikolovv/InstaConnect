namespace InstaConnect.Posts.Tests.Features.PostComments.Utilities;

public static class PostCommentReference
{
	extension(ICollection<PostComment> postComments)
	{
		public ICollection<PostComment> SetUser()
		{
			foreach (var postComment in postComments)
			{
				postComment.SetUser();
			}

			return postComments;
		}

		public ICollection<PostComment> SetPost()
		{
			foreach (var postComment in postComments)
			{
				postComment.SetPost();
			}

			return postComments;
		}

		public ICollection<PostCommentLike> PostCommentLikes => [.. postComments.SelectMany(p => p.PostCommentLikes)];

		public ICollection<PostCommentImage> PostCommentImages => [.. postComments.SelectMany(p => p.PostCommentImages)];

		public PostComment FirstByPostAndNotUser(Post post, User user)
		{
			return postComments.First(p => p.Id.Id == post.Id && p.UserId != user.Id);
		}

		public PostComment FirstNot(PostComment postComment)
		{
			return postComments.First(p => p.Id != postComment.Id);
		}

		public PostComment FirstByUserAndNotPost(User user, Post post)
		{
			return postComments.First(p => p.UserId == user.Id && p.Id.Id != post.Id);
		}
	}

	extension(PostComment? postComment)
	{
		public PostComment? SetUser()
		{
			postComment?.User?.AddPostComment(postComment);

			return postComment;
		}

		public PostComment? SetPost()
		{
			postComment?.Post?.AddPostComment(postComment);
			postComment?.Post?.SetUser();

			return postComment;
		}
	}
}
