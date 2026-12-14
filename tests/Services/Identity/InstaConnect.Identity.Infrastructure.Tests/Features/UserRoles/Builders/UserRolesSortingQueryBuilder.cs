namespace InstaConnect.Identity.Infrastructure.Tests.Features.UserRoles.Builders;

public class UserRolesSortingQueryBuilder
{
	private CommonSortOrder _sortOrder;
	private UserRolesSortTerm _sortTerm;

	public UserRolesSortingQueryBuilder()
	{
		_sortOrder = DataFaker.GetSortOrder();
		_sortTerm = UserRoleDataFaker.GetSortTerm();
	}

	public UserRolesSortingQueryBuilder WithSortOrder(IEnumTransformer<CommonSortOrder> transformer)
	{
		_sortOrder = transformer.Transform(_sortOrder);

		return this;
	}

	public UserRolesSortingQueryBuilder WithSortTerm(IEnumTransformer<UserRolesSortTerm> transformer)
	{
		_sortTerm = transformer.Transform(_sortTerm);

		return this;
	}

	public UserRolesSortingQuery Build()
	{
		return new(_sortOrder, _sortTerm);
	}
}
