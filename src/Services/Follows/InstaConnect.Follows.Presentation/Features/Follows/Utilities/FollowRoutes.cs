namespace InstaConnect.Follows.Presentation.Features.Follows.Utilities;

public static class FollowRoutes
{
	public const string Resource = "api/v{version:apiVersion}/followers/{followerId}/follows";

	public const string CurrentResource = "api/v{version:apiVersion}/followers/current/follows";

	public const string FollowingResource = "api/v{version:apiVersion}/followings/{followingId}/follows";

	public const string Id = "{followingId}";

	public const string Hub = "/hubs/follows";

	public const string Version1 = "1.0";
}

