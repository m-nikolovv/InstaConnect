namespace InstaConnect.Identity.Domain.Features.UserRoles.Models.Requests;

public record UserRoleInclude(ICollection<IdentityIncludeDescriptor> Descriptors)
	: Include<IdentityDestinationType, IdentityIncludeType, IdentityIncludeDescriptor>(Descriptors);
