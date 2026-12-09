namespace InstaConnect.Posts.Domain.Tests.Features.PostComments.Builders;

public class UpdatePostCommentCommandBuilder
{
	private string _id;
	private string _commentId;
	private string _content;

	public UpdatePostCommentCommandBuilder(PostComment postComment)
	{
		_id = postComment.Id.Id.Id;
		_commentId = postComment.Id.CommentId;
		_content = PostCommentDataFaker.GetContent();
	}

	public UpdatePostCommentCommandBuilder WithId(PostId id, IStringTransformer? transformer = null)
	{
		_id = transformer.TryTransform(id.Id);

		return this;
	}

	public UpdatePostCommentCommandBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public UpdatePostCommentCommandBuilder WithCommentId(PostCommentId commentId, IStringTransformer? transformer = null)
	{
		_commentId = transformer.TryTransform(commentId.CommentId);

		return this;
	}

	public UpdatePostCommentCommandBuilder WithCommentId(IStringTransformer transformer)
	{
		_commentId = transformer.Transform(_commentId);

		return this;
	}

	public UpdatePostCommentCommandBuilder WithContent(IStringTransformer transformer)
	{
		_content = transformer.Transform(_content);

		return this;
	}

	public UpdatePostCommentCommand Build()
	{
		return new(
			new(
				new(_id),
				_commentId),
			_content);
	}
}
