using InstaConnect.Identity.Presentation.Features.UserRoles.Utilities;

namespace InstaConnect.Identity.Presentation.Features.UserRoles.Models.Bodies;

public record AddUserRoleApiBody(Role Role = UserRoleDefaultValues.Role);
