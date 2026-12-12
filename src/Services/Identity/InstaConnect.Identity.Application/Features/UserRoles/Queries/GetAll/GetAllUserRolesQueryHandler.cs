using InstaConnect.Identity.Domain.Features.UserRoles.Abstractions;

namespace InstaConnect.Identity.Application.Features.UserRoles.Queries.GetAll;

internal class GetAllUserRolesQueryHandler : IQueryHandler<GetAllUserRolesQueryRequest, GetAllUserRolesQueryResponse>
{
	private readonly IApplicationMapper _mapper;
	private readonly IUserRoleQueryService _roleService;

	public GetAllUserRolesQueryHandler(
		IApplicationMapper mapper,
		IUserRoleQueryService roleService)
	{
		_mapper = mapper;
		_roleService = roleService;
	}

	public async Task<GetAllUserRolesQueryResponse> Handle(
		GetAllUserRolesQueryRequest request,
		CancellationToken cancellationToken)
	{
		var serviceRequest = _mapper.Map<GetAllUserRolesQuery>(request);
		var serviceResponse = await _roleService.GetAllAsync(serviceRequest, cancellationToken);

		var response = _mapper.Map<GetAllUserRolesQueryResponse>(serviceResponse);

		return response;
	}
}
