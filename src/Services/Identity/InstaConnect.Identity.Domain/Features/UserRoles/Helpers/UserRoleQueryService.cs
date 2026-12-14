namespace InstaConnect.Identity.Domain.Features.UserRoles.Helpers;

internal class UserRoleQueryService : IUserRoleQueryService
{
	private readonly IUserQueryRepository _repository;
	private readonly IUserRoleQueryRepository _roleRepository;
	private readonly IUserRoleCollectionResponseFactory _roleCollectionResponseFactory;

	public UserRoleQueryService(
		IUserQueryRepository repository,
		IUserRoleQueryRepository roleRepository,
		IUserRoleCollectionResponseFactory roleCollectionResponseFactory)
	{
		_repository = repository;
		_roleRepository = roleRepository;
		_roleCollectionResponseFactory = roleCollectionResponseFactory;
	}

	public async Task<UserRoleCollectionResponse> GetAllAsync(GetAllUserRolesQuery query, CancellationToken cancellationToken)
	{
		var user = await _repository.GetByIdAsync(query.Filter.Id, query.Current, cancellationToken);

		if (user == null)
		{
			throw new UserNotFoundException(query.Filter.Id);
		}

		var userRoles = await _roleRepository.GetAllAsync(
			query.Filter,
			query.Sorting,
			query.Pagination,
			query.Current,
			cancellationToken);

		var totalCount = await _roleRepository.GetTotalCountAsync(query.Filter, cancellationToken);

		return _roleCollectionResponseFactory.Create(user, userRoles, totalCount, query.Pagination);
	}
}
