namespace InstaConnect.Identity.Events.Features.UserRoles;

public record UserRoleDeletedEventRequest(UserRoleEventRequest UserRole) : IEventRequest;
