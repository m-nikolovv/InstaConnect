namespace InstaConnect.Identity.Domain.Tests.Features.UserRoles.Builders;

public class GetAllUserRolesQueryBuilder
{
	private string _id;
	private string _currentUserId;
	private int _page;
	private int _pageSize;
	private CommonSortOrder _sortOrder;
	private UserRolesSortTerm _sortTerm;

	public GetAllUserRolesQueryBuilder(UserRole userRole, UserId currentUserId)
	{
		_id = userRole.Id.Id.Id;
		_currentUserId = currentUserId.Id;
		_page = UserRoleDataFaker.GetPage();
		_pageSize = UserRoleDataFaker.GetPageSize();
		_sortOrder = DataFaker.GetSortOrder();
		_sortTerm = UserRoleDataFaker.GetSortTerm();
	}

	public GetAllUserRolesQueryBuilder WithId(UserId id, IStringTransformer? transformer = null)
	{
		_id = transformer.TryTransform(id.Id);

		return this;
	}

	public GetAllUserRolesQueryBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public GetAllUserRolesQueryBuilder WithCurrentUserId(UserId currentUserId, IStringTransformer? transformer = null)
	{
		_currentUserId = transformer.TryTransform(currentUserId.Id);

		return this;
	}

	public GetAllUserRolesQueryBuilder WithCurrentUserId(IStringTransformer transformer)
	{
		_currentUserId = transformer.Transform(_currentUserId);

		return this;
	}

	public GetAllUserRolesQueryBuilder WithPage(IIntTransformer transformer)
	{
		_page = transformer.Transform(_page);

		return this;
	}

	public GetAllUserRolesQueryBuilder WithPageSize(IIntTransformer transformer)
	{
		_pageSize = transformer.Transform(_pageSize);

		return this;
	}

	public GetAllUserRolesQueryBuilder WithSortOrder(IEnumTransformer<CommonSortOrder> transformer)
	{
		_sortOrder = transformer.Transform(_sortOrder);

		return this;
	}

	public GetAllUserRolesQueryBuilder WithSortTerm(IEnumTransformer<UserRolesSortTerm> transformer)
	{
		_sortTerm = transformer.Transform(_sortTerm);

		return this;
	}

	public GetAllUserRolesQuery Build()
	{
		return new(
			new(
				new(_id)),
			new(_sortOrder, _sortTerm),
			new(_page, _pageSize),
			new(
				new(_currentUserId)));
	}
}
