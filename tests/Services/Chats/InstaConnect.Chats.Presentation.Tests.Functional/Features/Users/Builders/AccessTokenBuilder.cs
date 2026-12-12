using InstaConnect.Chats.Domain.Features.Users.Models.Entities;
using InstaConnect.Chats.Domain.Features.Users.Models.ValueObjects;
using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Domain.Features.AccessTokens.Utilities;
using InstaConnect.Common.Domain.Features.Common.Extensions;
using InstaConnect.Common.Infrastructure.Features.AccessTokens.Abstractions;
using InstaConnect.Common.Tests.Features.DataAttributes.Claims.Base;

namespace InstaConnect.Chats.Presentation.Tests.Functional.Features.Users.Builders;

public class AccessTokenBuilder
{
	private string _id;
	private ApplicationClaims _applicationClaim;
	private readonly IBaseAccessTokenGenerator _baseAccessTokenGenerator;

	public AccessTokenBuilder(User user, IBaseAccessTokenGenerator baseAccessTokenGenerator)
	{
		_id = user.Id.Id;
		_applicationClaim = ApplicationClaims.None;
		_baseAccessTokenGenerator = baseAccessTokenGenerator;
	}

	public AccessTokenBuilder WithId(UserId id)
	{
		_id = id.Id;

		return this;
	}

	public AccessTokenBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public AccessTokenBuilder WithApplicationClaim(IApplicationClaimTransformer transformer)
	{
		_applicationClaim = transformer.Transform(_applicationClaim);

		return this;
	}

	public AccessToken Build()
	{
		return _baseAccessTokenGenerator.Generate([new(DefaultClaims.Id, _id), new(_applicationClaim.GetName(), _applicationClaim.GetName())]);
	}
}
