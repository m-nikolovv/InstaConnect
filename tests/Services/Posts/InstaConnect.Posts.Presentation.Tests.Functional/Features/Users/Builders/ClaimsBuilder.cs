using System.Security.Claims;

using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Domain.Features.AccessTokens.Utilities;
using InstaConnect.Common.Domain.Features.Common.Extensions;
using InstaConnect.Common.Tests.Features.DataAttributes.Base;
using InstaConnect.Common.Tests.Features.DataAttributes.Claims.Base;
using InstaConnect.Posts.Domain.Features.Users.Models.Entities;
using InstaConnect.Posts.Domain.Features.Users.Models.ValueObjects;

namespace InstaConnect.Posts.Presentation.Tests.Functional.Features.Users.Builders;

public class ClaimsBuilder
{
	private string _id;
	private ApplicationClaims? _applicationClaim;

	public ClaimsBuilder(User user)
	{
		_id = user.Id.Id;
	}

	public ClaimsBuilder WithId(UserId id, IStringTransformer transformer = null)
	{
		_id = transformer.TryTransform(id.Id);

		return this;
	}

	public ClaimsBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public ClaimsBuilder WithApplicationClaim(ApplicationClaims applicationClaim, IApplicationClaimTransformer transformer = null)
	{
		_applicationClaim = transformer.TryTransform(applicationClaim);

		return this;
	}

	public ClaimsBuilder WithApplicationClaim(IApplicationClaimTransformer transformer)
	{
		_applicationClaim = transformer.Transform(_applicationClaim ?? ApplicationClaims.None);

		return this;
	}

	public ICollection<Claim> Build()
	{
		if (_applicationClaim == null)
		{
			return [new(DefaultClaims.Id, _id)];
		}

		return [new(DefaultClaims.Id, _id), new(_applicationClaim.Value.GetName(), _applicationClaim.Value.GetName())];
	}
}
