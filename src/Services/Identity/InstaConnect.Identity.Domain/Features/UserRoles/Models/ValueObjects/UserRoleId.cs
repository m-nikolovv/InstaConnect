namespace InstaConnect.Identity.Domain.Features.UserRoles.Models.ValueObjects;

public record UserRoleId(UserId Id, Role Role) : IEntityId;
