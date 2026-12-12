namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Abstractions;

public interface IUserRoleFluent : IMongoDbFluent<UserRole, UserRoleId>
{
	public IUserRoleFluent Match(UserRolesFilterQuery filter);
	public IUserRoleFluent Match(UserRoleId filter);
	public IUserRoleFluent Match(IEnumerable<UserRoleId> filter);
	public IUserRoleResponseFluent ProjectToFullResponse(CurrentUserQuery currentUser);
	public IUserRoleResponseFluent ProjectToResponseWithoutUser(CurrentUserQuery currentUser);
	public IUserRoleFluent Include(UserRoleInclude include);
}
