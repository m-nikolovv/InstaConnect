namespace InstaConnect.Posts.Presentation.Tests.Features.PostCommentLikes.Builders;

public class DeleteCurrentPostCommentLikeApiRequestBuilderFactory
{
	public DeleteCurrentPostCommentLikeApiRequestBuilder Create(PostCommentLike postCommentLike)
	{
		return new(postCommentLike);
	}
}
