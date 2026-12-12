using InstaConnect.Common.Presentation.Features.Authorizations.Abstractions;

namespace InstaConnect.Identity.Presentation.Features.Users.Models.Requirements;

public record UserDeleteRequirement(ICollection<Role> AllowedRoles) : IRolesRequirement;
