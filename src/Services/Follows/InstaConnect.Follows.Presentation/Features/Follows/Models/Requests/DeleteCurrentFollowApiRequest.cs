namespace InstaConnect.Follows.Presentation.Features.Follows.Models.Requests;

public record DeleteCurrentFollowApiRequest(
	[UserIdFromClaim] string FollowerId,
	[FromRoute] string FollowingId
);
