using InstaConnect.Common.Domain.Features.AccessTokens.Models;
using InstaConnect.Common.Presentation.Features.Authorizations.Abstractions;
using InstaConnect.Posts.Presentation.Features.PostComments.Abstractions;
using InstaConnect.Posts.Presentation.Features.Posts.Abstractions;

namespace InstaConnect.Posts.Presentation.Features.PostComments.Models.Requirements;

public record PostCommentDeleteRequirement(string IdRouteKey, string CommentIdRouteKey, ICollection<ApplicationClaims> AllowedRoles) : IPostCommentOwnerRequirement, IPostOwnerRequirement, IRolesRequirement;
