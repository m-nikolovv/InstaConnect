namespace InstaConnect.Identity.Infrastructure.Features.UserRoles.Utilities;

public static class UserRoleCacheUtilities
{
	public const string GetResponseByIdKeyPrefix = "identity-user-roles-get-by-id-response";

	public static string GetResponseByIdKey(UserRoleId id, UserId currentUserId)
	{
		const string Format = "{0}:{1}:{2}";

		return Format.FormatCurrentCulture(
			GetResponseByIdKeyPrefix,
			id.Id.Id,
			id.Role);
	}

	public static IEnumerable<string> GetResponseByIdKeyRange(IEnumerable<UserRoleId> ids, UserId currentUserId)
	{
		return ids.Select(id => GetResponseByIdKey(id, currentUserId));
	}

	public static string GetTag(UserRoleId id)
	{
		const string Format = "identity:tags:user-roles:{0}:{1}";

		return Format.FormatCurrentCulture(
			id.Id.Id,
			id.Role);
	}

	public static IEnumerable<string> GetTagRange(IEnumerable<UserRoleId> ids)
	{
		return ids.Select(GetTag);
	}
}
