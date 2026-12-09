using Microsoft.AspNetCore.Authorization;

namespace InstaConnect.Posts.Presentation.Features.Posts.Abstractions;

public interface IPostOwnerRequirement : IAuthorizationRequirement
{
	public string IdRouteKey { get; }
}
