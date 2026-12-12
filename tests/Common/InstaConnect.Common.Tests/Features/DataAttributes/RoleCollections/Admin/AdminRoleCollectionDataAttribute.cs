using InstaConnect.Common.Tests.Features.DataAttributes.RoleCollections.Base;

namespace InstaConnect.Common.Tests.Features.DataAttributes.RoleCollections.Admin;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public abstract class AdminRoleCollectionDataAttribute : RoleCollectionDataAttribute
{
	protected AdminRoleCollectionDataAttribute() : base(new AdminRoleCollectionTransformer())
	{

	}
}
