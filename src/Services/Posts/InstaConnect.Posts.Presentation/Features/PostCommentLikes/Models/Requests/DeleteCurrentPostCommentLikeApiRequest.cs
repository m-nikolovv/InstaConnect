namespace InstaConnect.Posts.Presentation.Features.PostCommentLikes.Models.Requests;

public record DeleteCurrentPostCommentLikeApiRequest(
	[FromRoute] string Id,
	[FromRoute] string CommentId,
	[UserIdFromClaim] string UserId
);
