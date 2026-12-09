namespace InstaConnect.Posts.Domain.Tests.Features.Posts.Builders;

public class GetPostByIdQueryBuilder
{
	private string _id;
	private string _currentUserId;

	public GetPostByIdQueryBuilder(Post post)
	{
		_id = post.Id.Id;
		_currentUserId = post.UserId.Id;
	}

	public GetPostByIdQueryBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public GetPostByIdQueryBuilder WithCurrentUserId(IStringTransformer transformer)
	{
		_currentUserId = transformer.Transform(_currentUserId);

		return this;
	}

	public GetPostByIdQuery Build()
	{
		return new(
			new(_id),
			new(
				new(_currentUserId)));
	}
}
