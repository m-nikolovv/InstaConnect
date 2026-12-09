namespace InstaConnect.Posts.Domain.Tests.Features.PostComments.Builders;

public class DeletePostCommentCommandBuilder
{
	private string _id;
	private string _commentId;

	public DeletePostCommentCommandBuilder(PostComment postComment)
	{
		_id = postComment.Id.Id.Id;
		_commentId = postComment.Id.CommentId;
	}

	public DeletePostCommentCommandBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public DeletePostCommentCommandBuilder WithCommentId(IStringTransformer transformer)
	{
		_commentId = transformer.Transform(_commentId);

		return this;
	}

	public DeletePostCommentCommand Build()
	{
		return new(
			new(
				new(_id),
				_commentId));
	}
}
