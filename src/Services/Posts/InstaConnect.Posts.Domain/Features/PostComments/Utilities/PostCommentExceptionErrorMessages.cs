namespace InstaConnect.Posts.Domain.Features.PostComments.Utilities;

public static class PostCommentExceptionErrorMessages
{
	public static string GetNotFoundMessage(PostCommentId id)
	{
		const string Format = "PostComment(id: {0}, commentId: {1}) with that id does not exist";

		return Format.FormatCurrentCulture(id.Id.Id, id.CommentId);
	}

	public static string GetSortTermNotSupportedMessage(PostCommentsSortTerm sortTerm)
	{
		const string Format = "PostCommentsSortTerm(type: {0}) is not supported";

		return Format.FormatCurrentCulture(sortTerm);
	}

	public static string GetSortTermNotSupportedMessage(PostCommentsForUserSortTerm sortTerm)
	{
		const string Format = "PostCommentsForUserSortTerm(type: {0}) is not supported";

		return Format.FormatCurrentCulture(sortTerm);
	}
}
