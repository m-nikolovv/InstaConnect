namespace InstaConnect.Identity.Presentation.Tests.Features.Users.Builders;

public class GetCurrentUserDetailsByIdApiRequestBuilder
{
	private string _id;

	public GetCurrentUserDetailsByIdApiRequestBuilder(User user)
	{
		_id = user.Id.Id;
	}

	public GetCurrentUserDetailsByIdApiRequestBuilder WithId(UserId id, IStringTransformer? transformer = null)
	{
		_id = transformer.TryTransform(id.Id);

		return this;
	}

	public GetCurrentUserDetailsByIdApiRequestBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public GetCurrentUserDetailsByIdApiRequest Build()
	{
		return new(_id);
	}
}
