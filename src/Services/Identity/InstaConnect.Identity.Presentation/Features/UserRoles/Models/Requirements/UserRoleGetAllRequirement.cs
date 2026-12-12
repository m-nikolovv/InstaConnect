using InstaConnect.Common.Presentation.Features.Authorizations.Abstractions;

namespace InstaConnect.Identity.Presentation.Features.UserRoles.Models.Requirements;

public record UserRoleGetAllRequirement(ICollection<Role> AllowedRoles) : IRolesRequirement;
