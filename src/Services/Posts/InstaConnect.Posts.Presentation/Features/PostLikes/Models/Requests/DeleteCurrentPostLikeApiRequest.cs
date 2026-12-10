namespace InstaConnect.Posts.Presentation.Features.PostLikes.Models.Requests;

public record DeleteCurrentPostLikeApiRequest(
	[FromRoute] string Id,
	[UserIdFromClaim] string UserId
);
