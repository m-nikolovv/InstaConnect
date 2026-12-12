namespace InstaConnect.Identity.Application.Tests.Features.UserRoles.Builders;

public class GetAllUserRolesQueryRequestBuilder
{
	private string _id;
	private string _currentId;
	private int _page;
	private int _pageSize;
	private CommonSortOrder _sortOrder;
	private UserRolesSortTerm _sortTerm;

	public GetAllUserRolesQueryRequestBuilder(UserRole userRole, UserId currentId)
	{
		_id = userRole.Id.Id.Id;
		_currentId = currentId.Id;
		_page = UserRoleDataFaker.GetPage();
		_pageSize = UserRoleDataFaker.GetPageSize();
		_sortOrder = DataFaker.GetSortOrder();
		_sortTerm = UserRoleDataFaker.GetSortTerm();
	}

	public GetAllUserRolesQueryRequestBuilder WithId(UserId id, IStringTransformer? transformer = null)
	{
		_id = transformer.TryTransform(id.Id);

		return this;
	}

	public GetAllUserRolesQueryRequestBuilder WithId(IStringTransformer transformer)
	{
		_id = transformer.Transform(_id);

		return this;
	}

	public GetAllUserRolesQueryRequestBuilder WithCurrentId(UserId currentId, IStringTransformer? transformer = null)
	{
		_currentId = transformer.TryTransform(currentId.Id);

		return this;
	}

	public GetAllUserRolesQueryRequestBuilder WithCurrentId(IStringTransformer transformer)
	{
		_currentId = transformer.Transform(_currentId);

		return this;
	}

	public GetAllUserRolesQueryRequestBuilder WithPage(IIntTransformer transformer)
	{
		_page = transformer.Transform(_page);

		return this;
	}

	public GetAllUserRolesQueryRequestBuilder WithPageSize(IIntTransformer transformer)
	{
		_pageSize = transformer.Transform(_pageSize);

		return this;
	}

	public GetAllUserRolesQueryRequestBuilder WithSortOrder(IEnumTransformer<CommonSortOrder> transformer)
	{
		_sortOrder = transformer.Transform(_sortOrder);

		return this;
	}

	public GetAllUserRolesQueryRequestBuilder WithSortTerm(IEnumTransformer<UserRolesSortTerm> transformer)
	{
		_sortTerm = transformer.Transform(_sortTerm);

		return this;
	}

	public GetAllUserRolesQueryRequest Build()
	{
		return new(_id, _currentId, _sortOrder, _sortTerm, _page, _pageSize);
	}
}
