using InstaConnect.Common.Domain.Features.AccessTokens.Models;

using Microsoft.AspNetCore.Authorization;

namespace InstaConnect.Posts.Presentation.Features.Posts.Models.Requirements;

public record PostRolesRequirement(ICollection<ApplicationClaims> AllowedRoles) : IAuthorizationRequirement;
