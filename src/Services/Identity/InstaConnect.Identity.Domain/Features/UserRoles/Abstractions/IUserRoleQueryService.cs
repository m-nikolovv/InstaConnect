namespace InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;

public interface IUserRoleQueryService
{
	public Task<UserRoleCollectionResponse> GetAllAsync(GetAllUserRolesQuery query, CancellationToken cancellationToken);
}
