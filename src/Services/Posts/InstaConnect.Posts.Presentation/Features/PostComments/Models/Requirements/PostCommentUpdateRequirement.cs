using InstaConnect.Posts.Presentation.Features.PostComments.Abstractions;

namespace InstaConnect.Posts.Presentation.Features.PostComments.Models.Requirements;

public record PostCommentUpdateRequirement(string IdRouteKey, string CommentIdRouteKey) : IPostCommentOwnerRequirement;
