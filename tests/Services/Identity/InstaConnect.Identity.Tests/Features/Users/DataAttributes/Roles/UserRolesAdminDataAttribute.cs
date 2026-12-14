using InstaConnect.Common.Tests.Features.DataAttributes.RoleCollections.Admin;

namespace InstaConnect.Identity.Tests.Features.Users.DataAttributes.Roles;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class UserRolesAdminDataAttribute : AdminRoleCollectionDataAttribute
{
}
