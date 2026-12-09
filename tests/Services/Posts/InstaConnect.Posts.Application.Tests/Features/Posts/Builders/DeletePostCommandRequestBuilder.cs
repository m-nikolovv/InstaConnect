namespace InstaConnect.Posts.Application.Tests.Features.Posts.Builders;

public class DeletePostCommandRequestBuilder
{
	private string _id;

	public DeletePostCommandRequestBuilder(Post post)
	{
		_id = post.Id.Id;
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
