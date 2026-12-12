namespace InstaConnect.Identity.Tests.Features.UserRoles.Utilities;

public static class UserRoleDataFaker
{
	public static Role GetRole()
	{
		const Role Role = Role.Admin;

		return Role;
	}

	public static DateTimeOffset GetCreatedAtUtc()
	{
		return DataFaker.GetSoonDate();
	}

	public static int GetPage()
	{
		const int Page = 1;

		return Page;
	}

	public static int GetPageSize()
	{
		const int PageSize = 20;

		return PageSize;
	}

	public static UserRolesSortTerm GetSortTerm()
	{
		const UserRolesSortTerm SortTerm = UserRolesSortTerm.ByCreatedAt;

		return SortTerm;
	}
}
