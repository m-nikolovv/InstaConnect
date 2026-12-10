namespace InstaConnect.Posts.Presentation.Tests.Features.Posts.Builders;

public class DeletePostApiRequestBuilder
{
	private string _id;

	public DeletePostApiRequestBuilder(Post post)
	{
		_id = post.Id.Id;
	}

	public DeletePostApiRequestBuilder WithId(PostId id, IStringTransformer? transformer = null)
	{
		_id = transformer.TryTransform(id.Id);

		return this;
	}

	public DeletePostApiRequestBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public DeletePostApiRequest Build()
	{
		return new(_id);
	}
}
