using InstaConnect.Common.Domain.Features.Common.Abstractions;

namespace InstaConnect.Posts.Presentation.Features.Posts.Models.Options;

public record PostOptions(
	string HubRoute) : IApplicationOptions
{
	public const string SectionName = "PostConfiguration";
}
