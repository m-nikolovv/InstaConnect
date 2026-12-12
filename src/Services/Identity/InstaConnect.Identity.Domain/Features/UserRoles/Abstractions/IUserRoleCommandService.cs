namespace InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;

public interface IUserRoleCommandService
{
	public Task<UserRoleId> AddAsync(AddUserRoleCommand command, CancellationToken cancellationToken);

	public Task DeleteAsync(DeleteUserRoleCommand command, CancellationToken cancellationToken);
}
