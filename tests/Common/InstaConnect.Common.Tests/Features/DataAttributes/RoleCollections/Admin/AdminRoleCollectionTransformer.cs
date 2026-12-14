using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Tests.Features.DataAttributes.RoleCollections.Base;

namespace InstaConnect.Common.Tests.Features.DataAttributes.RoleCollections.Admin;

internal class AdminRoleCollectionTransformer : IRoleCollectionTransformer
{
	public ICollection<Role> Transform(ICollection<Role>? value)
	{
		return [Role.Admin];
	}
}
