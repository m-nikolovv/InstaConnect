using InstaConnect.Common.Domain.Features.AccessTokens.Models;

namespace InstaConnect.Identity.Application.Features.UserRoles.Commands.Add;

public record AddUserRoleCommandRequest(
	string Id,
	Role Role) : ICommandRequest<AddUserRoleCommandResponse>;
