using InstaConnect.Common.Tests.Features.DataAttributes.Claims.Empty;

namespace InstaConnect.Identity.Tests.Features.Users.DataAttributes.ApplicationClaim;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class UserApplicationClaimEmptyDataAttribute : EmptyApplicationClaimDataAttribute
{
}
