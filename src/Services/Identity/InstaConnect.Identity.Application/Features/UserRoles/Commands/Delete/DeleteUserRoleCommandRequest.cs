using InstaConnect.Common.Domain.Features.AccessTokens.Models;

namespace InstaConnect.Identity.Application.Features.UserRoles.Commands.Delete;

public record DeleteUserRoleCommandRequest(string Id, Role Role) : ICommandRequest;
