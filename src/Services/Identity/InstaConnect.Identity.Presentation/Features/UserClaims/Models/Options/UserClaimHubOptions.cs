using InstaConnect.Common.Domain.Features.Common.Abstractions;

namespace InstaConnect.Identity.Presentation.Features.UserClaims.Models.Options;

public record UserClaimHubOptions(
	string HubRoute) : IApplicationOptions
{
	public const string SectionName = "UserClaimHubConfiguration";
}
