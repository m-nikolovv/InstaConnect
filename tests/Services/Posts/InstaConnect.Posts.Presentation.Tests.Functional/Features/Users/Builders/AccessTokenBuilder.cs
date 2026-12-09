using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Domain.Features.AccessTokens.Utilities;
using InstaConnect.Common.Domain.Features.Common.Extensions;
using InstaConnect.Common.Infrastructure.Features.AccessTokens.Abstractions;
using InstaConnect.Common.Tests.Features.DataAttributes.Claims.Base;
using InstaConnect.Posts.Domain.Features.Users.Models.Entities;

namespace InstaConnect.Posts.Presentation.Tests.Functional.Features.Users.Builders;

public class AccessTokenBuilder
{
	private string _id;
	private ApplicationClaims? _applicationClaim;
	private readonly IBaseAccessTokenGenerator _baseAccessTokenGenerator;

	public AccessTokenBuilder(User user, IBaseAccessTokenGenerator baseAccessTokenGenerator)
	{
		_id = user.Id.Id;
		_applicationClaim = ApplicationClaims.None;
		_baseAccessTokenGenerator = baseAccessTokenGenerator;
	}

	public AccessTokenBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public AccessTokenBuilder WithApplicationClaim(IApplicationClaimTransformer transformer)
	{
		_applicationClaim = transformer.Transform(_applicationClaim ?? ApplicationClaims.None);

		return this;
	}

	public AccessToken Build()
	{
		if (_applicationClaim == null)
		{
			return _baseAccessTokenGenerator.Generate([new(DefaultClaims.Id, _id)]);
		}

		return _baseAccessTokenGenerator.Generate([new(DefaultClaims.Id, _id), new(_applicationClaim.Value.GetName(), _applicationClaim.Value.GetName())]);
	}
}
