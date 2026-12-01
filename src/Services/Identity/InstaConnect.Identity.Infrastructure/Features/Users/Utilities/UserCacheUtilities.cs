
namespace InstaConnect.Identity.Infrastructure.Features.Users.Utilities;

public static class UserCacheUtilities
{
	public const string GetResponseByIdKeyPrefix = "identity-users-get-by-id-response";

	public static string GetResponseByIdKey(UserId id, UserId currentUserId)
	{
		const string Format = "{0}:{1}";

		return Format.FormatCurrentCulture(
			GetResponseByIdKeyPrefix,
			id.Id);
	}

	public static string GetTag(UserId id)
	{
		const string Format = "identity:tags:users:{0}";

		return Format.FormatCurrentCulture(id.Id);
	}

	public static IEnumerable<string> GetTagRange(IEnumerable<UserId> ids)
	{
		return ids.Select(GetTag);
	}
}
