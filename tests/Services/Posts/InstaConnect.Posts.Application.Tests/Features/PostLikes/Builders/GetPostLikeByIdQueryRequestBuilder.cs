namespace InstaConnect.Posts.Application.Tests.Features.PostLikes.Builders;

public class GetPostLikeByIdQueryRequestBuilder
{
	private string _id;
	private string _userId;
	private string _currentUserId;

	public GetPostLikeByIdQueryRequestBuilder(PostLike postLike, UserId currentUserId)
	{
		_id = postLike.Id.Id.Id;
		_userId = postLike.Id.UserId.Id;
		_currentUserId = currentUserId.Id;
	}

	public GetPostLikeByIdQueryRequestBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public GetPostLikeByIdQueryRequestBuilder WithUserId(IStringTransformer transformer)
	{
		_userId = transformer.Transform(_userId);

		return this;
	}

	public GetPostLikeByIdQueryRequestBuilder WithCurrentUserId(IStringTransformer transformer)
	{
		_currentUserId = transformer.Transform(_currentUserId);

		return this;
	}

	public GetPostLikeByIdQueryRequest Build()
	{
		return new(_id, _userId, _currentUserId);
	}
}
