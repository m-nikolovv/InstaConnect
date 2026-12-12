namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Abstractions;

public interface IUserRoleFluentFactory
{
	public IUserRoleFluent Create(IAggregateFluent<UserRole> fluent);
}
