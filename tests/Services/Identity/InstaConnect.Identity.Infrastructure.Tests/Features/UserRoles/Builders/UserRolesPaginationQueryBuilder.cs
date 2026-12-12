using InstaConnect.Common.Tests.Features.DataAttributes.Ints.Base;

namespace InstaConnect.Identity.Infrastructure.Tests.Features.UserRoles.Builders;

public class UserRolesPaginationQueryBuilder
{
	private int _page;
	private int _pageSize;

	public UserRolesPaginationQueryBuilder()
	{
		_page = UserRoleDataFaker.GetPage();
		_pageSize = UserRoleDataFaker.GetPageSize();
	}

	public UserRolesPaginationQueryBuilder WithPage(IIntTransformer transformer)
	{
		_page = transformer.Transform(_page);

		return this;
	}

	public UserRolesPaginationQueryBuilder WithPageSize(IIntTransformer transformer)
	{
		_pageSize = transformer.Transform(_pageSize);

		return this;
	}

	public UserRolesPaginationQuery Build()
	{
		return new(_page, _pageSize);
	}
}
