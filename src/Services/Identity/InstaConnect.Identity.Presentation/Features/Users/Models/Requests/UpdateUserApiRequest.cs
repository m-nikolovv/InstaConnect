using InstaConnect.Identity.Presentation.Features.Users.Models.Forms;

namespace InstaConnect.Identity.Presentation.Features.Users.Models.Requests;

public record UpdateUserApiRequest(
	[UserIdFromClaim] string Id,
	[FromForm(Name = "")] UpdateUserApiForm Form
);
