using System.IdentityModel.Tokens.Jwt;
using System.Text.Json;

using InstaConnect.Chats.Domain.Features.Users.Models.Entities;
using InstaConnect.Chats.Domain.Features.Users.Models.ValueObjects;
using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Domain.Features.AccessTokens.Utilities;
using InstaConnect.Common.Domain.Features.Common.Extensions;
using InstaConnect.Common.Infrastructure.Features.AccessTokens.Abstractions;
using InstaConnect.Common.Tests.Features.DataAttributes.RoleCollections.Base;

namespace InstaConnect.Chats.Presentation.Tests.Functional.Features.Users.Builders;

public class AccessTokenBuilder
{
	private string _id;
	private ICollection<Role> _roles;
	private readonly IBaseAccessTokenGenerator _baseAccessTokenGenerator;

	public AccessTokenBuilder(User user, IBaseAccessTokenGenerator baseAccessTokenGenerator)
	{
		_id = user.Id.Id;
		_roles = [];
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

	public AccessTokenBuilder WithRoles(IRoleCollectionTransformer transformer)
	{
		_roles = transformer.Transform(_roles);

		return this;
	}

	public AccessTokenBuilder WithAdminRole()
	{
		_roles = [.. _roles, Role.Admin];

		return this;
	}

	public AccessToken Build()
	{
		var roles = JsonSerializer.Serialize(_roles.Select(r => r.GetName()));

		return _baseAccessTokenGenerator.Generate([new(DefaultClaims.Id, _id), new(DefaultClaims.Roles, roles, JsonClaimValueTypes.JsonArray)]);
	}
}
