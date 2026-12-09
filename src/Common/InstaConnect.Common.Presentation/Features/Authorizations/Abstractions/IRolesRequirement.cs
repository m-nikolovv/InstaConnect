using InstaConnect.Common.Domain.Features.AccessTokens.Models;

using Microsoft.AspNetCore.Authorization;

namespace InstaConnect.Common.Presentation.Features.Authorizations.Abstractions;

public interface IRolesRequirement : IAuthorizationRequirement
{
	public ICollection<ApplicationClaims> AllowedRoles { get; }
}
