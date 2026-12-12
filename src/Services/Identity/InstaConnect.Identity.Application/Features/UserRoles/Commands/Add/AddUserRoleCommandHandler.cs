using InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;

namespace InstaConnect.Identity.Application.Features.UserRoles.Commands.Add;

internal class AddUserRoleCommandHandler : ICommandHandler<AddUserRoleCommandRequest, AddUserRoleCommandResponse>
{
	private readonly IApplicationMapper _mapper;
	private readonly IUserRoleCommandService _roleService;

	public AddUserRoleCommandHandler(
		IApplicationMapper mapper,
		IUserRoleCommandService roleService)
	{
		_mapper = mapper;
		_roleService = roleService;
	}

	public async Task<AddUserRoleCommandResponse> Handle(AddUserRoleCommandRequest request, CancellationToken cancellationToken)
	{
		var serviceRequest = _mapper.Map<AddUserRoleCommand>(request);
		var serviceResponse = await _roleService.AddAsync(serviceRequest, cancellationToken);

		var response = _mapper.Map<AddUserRoleCommandResponse>(serviceResponse);

		return response;
	}
}
