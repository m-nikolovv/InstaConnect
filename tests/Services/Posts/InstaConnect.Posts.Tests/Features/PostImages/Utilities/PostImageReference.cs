using InstaConnect.Posts.Domain.Features.PostImages.Extensions;

namespace InstaConnect.Posts.Tests.Features.PostImages.Utilities;

public static class PostImageReference
{
	extension(ICollection<PostImage> postImages)
	{
		public PostImage FirstNot(PostImage postImage)
		{
			return postImages.First(p => p.Id != postImage.Id);
		}

		public PostImage FirstByNotPost(Post post)
		{
			return postImages.First(p => p.Id.Id != post.Id);
		}
	}

	extension(Post? post)
	{
		public Post? SetPostImages()
		{
			post?.PostImages.AddPost(post);

			return post;
		}
	}
}
