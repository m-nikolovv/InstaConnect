namespace InstaConnect.Identity.Application.Tests.Features.RefreshTokens.Builders;

public class DeleteRefreshTokenCommandRequestBuilder
{
	private string _id;
	private string _value;

	public DeleteRefreshTokenCommandRequestBuilder(RefreshToken refreshToken)
	{
		_id = refreshToken.Id.Id.Id;
		_value = refreshToken.Id.Value;
	}

	public DeleteRefreshTokenCommandRequestBuilder WithId(UserId id, IStringTransformer? transformer = null)
	{
		_id = transformer.TryTransform(id.Id);

		return this;
	}

	public DeleteRefreshTokenCommandRequestBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public DeleteRefreshTokenCommandRequestBuilder WithValue(IStringTransformer transformer)
	{
		_value = transformer.Transform(_value);

		return this;
	}

	public DeleteRefreshTokenCommandRequest Build()
	{
		return new(_id, _value);
	}
}
