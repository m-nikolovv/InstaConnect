namespace InstaConnect.Identity.Tests.Features.UserRoles.DataAttributes.Roles;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class UserRoleRoleEmptyWithMessageDataAttribute : EmptyEnumWithMessageDataAttribute<Role>;
