using InstaConnect.Common.Domain.Features.Common.Abstractions;

namespace InstaConnect.Identity.Presentation.Features.UserClaims.Models.Options;

public record UserClaimOptions(
	string HubRoute) : IApplicationOptions
{
	public const string SectionName = "UserClaimConfiguration";
}
