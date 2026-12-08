namespace InstaConnect.Posts.Domain.Tests.Features.Posts.Builders;

public class DeletePostCommandBuilder
{
	private string _id;

	public DeletePostCommandBuilder(Post post)
	{
		_id = post.Id.Id;
	}

	public DeletePostCommandBuilder WithId(PostId id, IStringTransformer? transformer = null)
	{
		_id = transformer.TryTransform(id.Id);

		return this;
	}

	public DeletePostCommandBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public DeletePostCommand Build()
	{
		return new(
			new(_id));
	}
}
