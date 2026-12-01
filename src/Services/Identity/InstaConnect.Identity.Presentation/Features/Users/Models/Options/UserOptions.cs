using InstaConnect.Common.Domain.Features.Common.Abstractions;

namespace InstaConnect.Identity.Presentation.Features.Users.Models.Options;

public record UserOptions(
	string HubRoute) : IApplicationOptions
{
	public const string SectionName = "UserConfiguration";
}
