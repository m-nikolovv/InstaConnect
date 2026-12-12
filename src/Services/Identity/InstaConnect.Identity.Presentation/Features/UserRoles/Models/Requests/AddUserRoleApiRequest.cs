using InstaConnect.Identity.Presentation.Features.UserRoles.Models.Bodies;

namespace InstaConnect.Identity.Presentation.Features.UserRoles.Models.Requests;

public record AddUserRoleApiRequest(
	[FromRoute] string Id,
	[FromBody] AddUserRoleApiBody Body);
