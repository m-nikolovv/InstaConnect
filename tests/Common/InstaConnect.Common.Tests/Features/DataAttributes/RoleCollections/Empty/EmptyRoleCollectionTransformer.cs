using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Tests.Features.DataAttributes.RoleCollections.Base;

namespace InstaConnect.Common.Tests.Features.DataAttributes.RoleCollections.Empty;

internal class EmptyRoleCollectionTransformer : IRoleCollectionTransformer
{
	public ICollection<Role> Transform(ICollection<Role>? value)
	{
		return [];
	}
}
