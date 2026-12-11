using InstaConnect.Common.Tests.Features.DataAttributes.Claims.Admin;

namespace InstaConnect.Identity.Tests.Features.Users.DataAttributes.ApplicationClaim;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class UserApplicationClaimAdminDataAttribute : AdminApplicationClaimDataAttribute
{
}
