namespace InstaConnect.Identity.Application.Features.Users.Commands.Update;

public class UpdateUserCommandHandler : ICommandHandler<UpdateUserCommandRequest, UpdateUserCommandResponse>
{
	private readonly IApplicationMapper _mapper;
	private readonly IUserCommandService _service;

	public UpdateUserCommandHandler(
		IApplicationMapper mapper,
		IUserCommandService service)
	{
		_mapper = mapper;
		_service = service;
	}

	public async Task<UpdateUserCommandResponse> Handle(
		UpdateUserCommandRequest request,
		CancellationToken cancellationToken)
	{
		var serviceRequest = _mapper.Map<UpdateUserCommand>(request);
		var serviceResponse = await _service.UpdateAsync(serviceRequest, cancellationToken);

		var response = _mapper.Map<UpdateUserCommandResponse>(serviceResponse);

		return response;
	}
}
