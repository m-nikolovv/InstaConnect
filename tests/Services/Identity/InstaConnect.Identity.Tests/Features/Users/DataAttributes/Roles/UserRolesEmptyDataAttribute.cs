using InstaConnect.Common.Tests.Features.DataAttributes.RoleCollections.Empty;

namespace InstaConnect.Identity.Tests.Features.Users.DataAttributes.Roles;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class UserRolesEmptyDataAttribute : EmptyRoleCollectionDataAttribute
{
}
