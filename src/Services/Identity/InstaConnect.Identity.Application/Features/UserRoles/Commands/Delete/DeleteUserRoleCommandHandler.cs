using InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;

namespace InstaConnect.Identity.Application.Features.UserRoles.Commands.Delete;

internal class DeleteUserRoleCommandHandler : ICommandHandler<DeleteUserRoleCommandRequest>
{
	private readonly IApplicationMapper _mapper;
	private readonly IUserRoleCommandService _roleService;

	public DeleteUserRoleCommandHandler(
		IApplicationMapper mapper,
		IUserRoleCommandService roleService)
	{
		_mapper = mapper;
		_roleService = roleService;
	}

	public async Task Handle(
		DeleteUserRoleCommandRequest request,
		CancellationToken cancellationToken)
	{
		var serviceRequest = _mapper.Map<DeleteUserRoleCommand>(request);
		await _roleService.DeleteAsync(serviceRequest, cancellationToken);
	}
}
