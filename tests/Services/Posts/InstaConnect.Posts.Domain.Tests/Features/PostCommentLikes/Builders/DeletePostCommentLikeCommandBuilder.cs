namespace InstaConnect.Posts.Domain.Tests.Features.PostCommentLikes.Builders;

public class DeletePostCommentLikeCommandBuilder
{
	private string _id;
	private string _commentId;
	private string _userId;

	public DeletePostCommentLikeCommandBuilder(PostCommentLike postCommentLike)
	{
		_id = postCommentLike.Id.CommentId.Id.Id;
		_commentId = postCommentLike.Id.CommentId.CommentId;
		_userId = postCommentLike.Id.UserId.Id;
	}

	public DeletePostCommentLikeCommandBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public DeletePostCommentLikeCommandBuilder WithCommentId(IStringTransformer transformer)
	{
		_commentId = transformer.Transform(_commentId);

		return this;
	}

	public DeletePostCommentLikeCommandBuilder WithUserId(IStringTransformer transformer)
	{
		_userId = transformer.Transform(_userId);

		return this;
	}

	public DeletePostCommentLikeCommand Build()
	{
		return new(
			new(
				new(
					new(_id),
					_commentId),
				new(_userId)));
	}
}
