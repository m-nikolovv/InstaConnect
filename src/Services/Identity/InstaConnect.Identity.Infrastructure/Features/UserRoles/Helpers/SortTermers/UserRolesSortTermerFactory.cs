using InstaConnect.Identity.Domain.Features.UserRoles.Exceptions;

namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Helpers.SortTermers;

internal class UserRolesSortTermerFactory : IUserRolesSortTermerFactory
{
	private readonly IEnumerable<IUserRolesSortTermer> _sortTermer;

	public UserRolesSortTermerFactory(IEnumerable<IUserRolesSortTermer> sortTermer)
	{
		_sortTermer = sortTermer;
	}

	public IUserRolesSortTermer Create(UserRolesSortTerm sortTerm)
	{
		var sortTermer = _sortTermer.FirstOrDefault(s => s.SortTerm == sortTerm);

		if (sortTermer == null)
		{
			throw new UserRolesSortTermNotSupportedException(sortTerm);
		}

		return sortTermer;
	}
}
