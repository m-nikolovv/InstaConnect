namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Abstractions;

public interface IUserRoleResponseFluent : IMongoDbResponseFluent<UserRoleResponse>
{
	public IUserRoleResponseFluent Sort(UserRolesSortingQuery query);
	public IUserRoleResponseFluent Paginate(UserRolesPaginationQuery query);
}
