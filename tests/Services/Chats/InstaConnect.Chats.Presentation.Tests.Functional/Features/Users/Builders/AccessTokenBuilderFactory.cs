using InstaConnect.Chats.Domain.Features.Users.Models.Entities;
using InstaConnect.Common.Infrastructure.Features.AccessTokens.Abstractions;

namespace InstaConnect.Chats.Presentation.Tests.Functional.Features.Users.Builders;

public class AccessTokenBuilderFactory
{
	private readonly IBaseAccessTokenGenerator _baseAccessTokenGenerator;

	public AccessTokenBuilderFactory(IBaseAccessTokenGenerator baseAccessTokenGenerator)
	{
		_baseAccessTokenGenerator = baseAccessTokenGenerator;
	}

	public AccessTokenBuilder Create(User user)
	{
		return new(user, _baseAccessTokenGenerator);
	}
}
