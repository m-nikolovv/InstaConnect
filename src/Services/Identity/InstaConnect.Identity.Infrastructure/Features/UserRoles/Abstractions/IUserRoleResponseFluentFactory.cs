namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Abstractions;

public interface IUserRoleResponseFluentFactory
{
	public IUserRoleResponseFluent Create(IAggregateFluent<UserRoleResponse> fluent);
}
