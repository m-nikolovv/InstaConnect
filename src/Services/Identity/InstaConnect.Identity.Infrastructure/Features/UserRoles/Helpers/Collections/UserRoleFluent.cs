using InstaConnect.Identity.Infrastructure.Features.UserRoles.Extensions;

namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Helpers.Collections;

internal class UserRoleFluent : IUserRoleFluent
{
	private readonly IUserRoleIncluderFactory _includerFactory;
	private readonly IUserRoleResponseFluentFactory _responseFluentFactory;
	private readonly IMongoDbFluentHandler<UserRole, UserRoleId> _fluentHandler;

	public UserRoleFluent(
		IUserRoleIncluderFactory includerFactory,
		IUserRoleResponseFluentFactory responseFluentFactory,
		IMongoDbFluentHandler<UserRole, UserRoleId> fluentHandler)
	{
		_fluentHandler = fluentHandler;
		_includerFactory = includerFactory;
		_responseFluentFactory = responseFluentFactory;
	}

	public IUserRoleFluent Include(UserRoleInclude include)
	{
		_fluentHandler.Include(_includerFactory, include);

		return this;
	}

	public IUserRoleFluent Match(UserRolesFilterQuery filter)
	{
		_fluentHandler.Match(filter.GetFilter());

		return this;
	}

	public IUserRoleFluent Match(UserRoleId filter)
	{
		_fluentHandler.Match(filter.GetFilter());

		return this;
	}

	public IUserRoleFluent Match(IEnumerable<UserRoleId> filter)
	{
		_fluentHandler.Match(filter.GetFilter());

		return this;
	}

	public IUserRoleResponseFluent ProjectToFullResponse(CurrentUserQuery currentUser)
	{
		var projection = Builders<UserRole>.Projection.Expression(
			uc => new UserRoleResponse(
				uc.Id,
				new UserResponse(
					uc.User!.Id,
					uc.User.FirstName,
					uc.User.LastName,
					uc.User.Email,
					uc.User.Name,
					uc.User.ProfileImageUrl,
					uc.User.CreatedAtUtc,
					uc.User.UpdatedAtUtc),
				uc.CreatedAtUtc));
		var fluent = _fluentHandler.Project(projection);

		return _responseFluentFactory.Create(fluent);
	}

	public IUserRoleResponseFluent ProjectToResponseWithoutUser(CurrentUserQuery currentUser)
	{
		var projection = Builders<UserRole>.Projection.Expression(
			uc => new UserRoleResponse(
				uc.Id,
				null,
				uc.CreatedAtUtc));
		var fluent = _fluentHandler.Project(projection);

		return _responseFluentFactory.Create(fluent);
	}

	public IMongoDbFluent<UserRole, UserRoleId> Match(FilterDefinition<UserRole> filterDefinition)
	{
		_fluentHandler.Match(filterDefinition);

		return this;
	}

	public async Task<UserRole?> FirstOrDefaultAsync(CancellationToken cancellationToken)
	{
		return await _fluentHandler.FirstOrDefaultAsync(cancellationToken);
	}

	public async Task<long> GetCountAsync(CancellationToken cancellationToken)
	{
		return await _fluentHandler.GetCountAsync(cancellationToken);
	}

	public async Task<ICollection<UserRole>> ToListAsync(CancellationToken cancellationToken)
	{
		return await _fluentHandler.ToListAsync(cancellationToken);
	}

	public async Task<bool> AnyAsync(CancellationToken cancellationToken)
	{
		return await _fluentHandler.AnyAsync(cancellationToken);
	}

	public async Task<ICollection<UserRoleId>> GetIdsAsync(CancellationToken cancellationToken)
	{
		return await _fluentHandler.GetIdsAsync(cancellationToken);
	}
}
