namespace InstaConnect.Posts.Domain.Features.Posts.Utilities;

public static class PostExceptionErrorMessages
{
	public static string GetNotFoundMessage(PostId id)
	{
		const string Format = "Post(id: {0}) with that id does not exist";

		return Format.FormatCurrentCulture(id.Id);
	}

	public static string GetSortTermNotSupportedMessage(PostsSortTerm sortTerm)
	{
		const string Format = "PostsSortTerm(type: {0}) is not supported";

		return Format.FormatCurrentCulture(sortTerm);
	}

	public static string GetSortTermNotSupportedMessage(PostsForUserSortTerm sortTerm)
	{
		const string Format = "PostsForUserSortTerm(type: {0}) is not supported";

		return Format.FormatCurrentCulture(sortTerm);
	}
}
