namespace InstaConnect.Identity.Events.Features.UserRoles;

public record UserRoleAddedEventRequest(UserRoleEventRequest UserRole) : IEventRequest;
