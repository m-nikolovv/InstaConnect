namespace InstaConnect.Posts.Presentation.Tests.Features.PostComments.Builders;

public class UpdatePostCommentApiRequestBuilder
{
	private string _id;
	private string _commentId;
	private string _content;

	public UpdatePostCommentApiRequestBuilder(PostComment postComment)
	{
		_id = postComment.Id.Id.Id;
		_commentId = postComment.Id.CommentId;
		_content = PostCommentDataFaker.GetContent();
	}

	public UpdatePostCommentApiRequestBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public UpdatePostCommentApiRequestBuilder WithCommentId(IStringTransformer transformer)
	{
		_commentId = transformer.Transform(_commentId);

		return this;
	}

	public UpdatePostCommentApiRequestBuilder WithContent(IStringTransformer transformer)
	{
		_content = transformer.Transform(_content);

		return this;
	}

	public UpdatePostCommentApiRequest Build()
	{
		return new(
			_id,
			_commentId,
			new(_content)
		);
	}
}
