namespace InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;

public interface IUserRoleCollectionResponseFactory
{
	public UserRoleCollectionResponse Create(UserResponse? user, ICollection<UserRoleResponse> userRoles, long totalCount, UserRolesPaginationQuery pagination);
}
