using InstaConnect.Posts.Domain.Features.PostCommentImages.Extensions;

namespace InstaConnect.Posts.Tests.Features.PostCommentImages.Utilities;

public static class PostCommentImageReference
{
	extension(ICollection<PostCommentImage> postCommentImages)
	{
		public PostCommentImage FirstNot(PostCommentImage postCommentImage)
		{
			return postCommentImages.First(p => p.Id != postCommentImage.Id);
		}

		public PostCommentImage FirstByNotPostComment(PostComment postComment)
		{
			return postCommentImages.First(p => p.Id.Id != postComment.Id);
		}
	}

	extension(PostComment? postComment)
	{
		public PostComment? SetPostCommentImages()
		{
			postComment?.PostCommentImages.AddPostComment(postComment);

			return postComment;
		}
	}
}
