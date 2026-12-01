namespace InstaConnect.Posts.Tests.Features.PostCommentImages.Utilities;

public static class PostCommentImageGenerator
{
	extension(PostCommentImage basePostCommentImage)
	{
		public ICollection<PostCommentImage> GenerateAttached(IEnumerable<PostComment> postComments)
		{
			var postCommentImages = basePostCommentImage.Generate(postComments);

			foreach (var postCommentImage in postCommentImages.Where(p => p != basePostCommentImage))
			{
				postCommentImage.PostComment!.AddPostCommentImage(postCommentImage);
			}

			return postCommentImages;
		}

		public ICollection<PostCommentImage> Generate(IEnumerable<PostComment> postComments)
		{
			return [.. postComments
				.SelectMany(postComment =>
					Enumerable.Range(default, PostCommentImageDataFaker.GetImagesCount()).Select(_ =>
					{
						var postCommentImage = new PostCommentImage(
							new(postComment.Id, PostCommentImageDataFaker.GetImageId()),
							new(PostCommentImageDataFaker.GetUrl()),
							PostCommentImageDataFaker.GetCreatedAtUtc());

						postCommentImage.AddPostComment(postComment);

						return postCommentImage;
					}))
				.Prepend(basePostCommentImage)
				.GroupBy(postCommentImage => postCommentImage.Id.Id)
				.SelectMany(postCommentImages => postCommentImages.Take(PostCommentImageDataFaker.GetImagesCount()))];
		}
	}
}
