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

	public DeleteCurrentPostLikeApiRequestBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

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
