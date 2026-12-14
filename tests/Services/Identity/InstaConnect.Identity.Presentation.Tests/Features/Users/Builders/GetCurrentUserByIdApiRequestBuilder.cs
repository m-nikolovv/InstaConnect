namespace InstaConnect.Identity.Presentation.Tests.Features.Users.Builders;

public class GetCurrentUserByIdApiRequestBuilder
{
	private string _id;

	public GetCurrentUserByIdApiRequestBuilder(User user)
	{
		_id = user.Id.Id;
	}

	public GetCurrentUserByIdApiRequestBuilder WithId(UserId id, IStringTransformer? transformer = null)
	{
		_id = transformer.TryTransform(id.Id);

		return this;
	}

	public GetCurrentUserByIdApiRequestBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public GetCurrentUserByIdApiRequest Build()
	{
		return new(_id);
	}
}
