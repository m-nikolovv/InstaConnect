using InstaConnect.Common.Presentation.Features.Authorizations.Abstractions;

namespace InstaConnect.Identity.Presentation.Features.Users.Models.Requirements;

public record UserGetDetailsByIdRequirement(ICollection<Role> AllowedRoles) : IRolesRequirement;
