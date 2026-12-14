namespace InstaConnect.Follows.Presentation.Tests.Features.Follows.Builders;

public class DeleteCurrentFollowApiRequestBuilder
{
	private string _followerId;
	private string _followingId;

	public DeleteCurrentFollowApiRequestBuilder(Follow follow)
	{
		_followerId = follow.Id.FollowerId.Id;
		_followingId = follow.Id.FollowingId.Id;
	}

	public DeleteCurrentFollowApiRequestBuilder WithFollowerId(UserId followerId, IStringTransformer? transformer = null)
	{
		_followerId = transformer.TryTransform(followerId.Id);

		return this;
	}

	public DeleteCurrentFollowApiRequestBuilder WithFollowerId(IStringTransformer transformer)
	{
		_followerId = transformer.Transform(_followerId);

		return this;
	}

	public DeleteCurrentFollowApiRequestBuilder WithFollowingId(UserId followingId, IStringTransformer? transformer = null)
	{
		_followingId = transformer.TryTransform(followingId.Id);

		return this;
	}

	public DeleteCurrentFollowApiRequestBuilder WithFollowingId(IStringTransformer transformer)
	{
		_followingId = transformer.Transform(_followingId);

		return this;
	}

	public DeleteCurrentFollowApiRequest Build()
	{
		return new(_followerId, _followingId);
	}
}
