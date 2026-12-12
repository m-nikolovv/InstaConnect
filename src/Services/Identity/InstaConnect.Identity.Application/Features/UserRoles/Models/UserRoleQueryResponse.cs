using InstaConnect.Common.Domain.Features.AccessTokens.Models;

namespace InstaConnect.Identity.Application.Features.UserRoles.Models;

public record UserRoleQueryResponse(
	string Id,
	Role Role,
	UserQueryResponse? User,
	DateTimeOffset CreatedAtUtc);
