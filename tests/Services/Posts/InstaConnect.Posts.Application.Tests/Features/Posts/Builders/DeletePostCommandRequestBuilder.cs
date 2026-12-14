namespace InstaConnect.Posts.Application.Tests.Features.Posts.Builders;

public class DeletePostCommandRequestBuilder
{
	private string _id;

	public DeletePostCommandRequestBuilder(Post post)
	{
		_id = post.Id.Id;
	}

	public DeletePostCommandRequestBuilder WithId(PostId id, IStringTransformer? transformer = null)
	{
		_id = transformer.TryTransform(id.Id);

		return this;
	}

	public DeletePostCommandRequestBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public DeletePostCommandRequest Build()
	{
		return new(_id);
	}
}
