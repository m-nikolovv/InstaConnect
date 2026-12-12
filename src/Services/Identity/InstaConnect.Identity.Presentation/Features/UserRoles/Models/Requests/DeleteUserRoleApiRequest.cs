using InstaConnect.Identity.Presentation.Features.UserRoles.Utilities;

namespace InstaConnect.Identity.Presentation.Features.UserRoles.Models.Requests;

public record DeleteUserRoleApiRequest(
	[FromRoute] string Id,
	[FromRoute] Role Role = UserRoleDefaultValues.Role);
