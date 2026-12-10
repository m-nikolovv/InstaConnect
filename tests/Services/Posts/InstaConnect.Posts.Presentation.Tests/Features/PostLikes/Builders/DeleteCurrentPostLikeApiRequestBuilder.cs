namespace InstaConnect.Posts.Presentation.Tests.Features.PostLikes.Builders;

public class DeleteCurrentPostLikeApiRequestBuilder
{
	private string _id;
	private string _userId;

	public DeleteCurrentPostLikeApiRequestBuilder(PostLike postLike)
	{
		_id = postLike.Id.Id.Id;
		_userId = postLike.Id.UserId.Id;
	}

	public DeleteCurrentPostLikeApiRequestBuilder WithId(PostId id, IStringTransformer? transformer = null)
	{
		_id = transformer.TryTransform(id.Id);

		return this;
	}

	public DeleteCurrentPostLikeApiRequestBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public DeleteCurrentPostLikeApiRequestBuilder WithUserId(UserId userId, IStringTransformer? transformer = null)
	{
		_userId = transformer.TryTransform(userId.Id);

		return this;
	}

	public DeleteCurrentPostLikeApiRequestBuilder WithUserId(IStringTransformer transformer)
	{
		_userId = transformer.Transform(_userId);

		return this;
	}

	public DeleteCurrentPostLikeApiRequest Build()
	{
		return new(_id, _userId);
	}
}
