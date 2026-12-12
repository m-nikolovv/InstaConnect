using InstaConnect.Identity.Domain.Features.UserRoles.Models.Requests;
using InstaConnect.Identity.Presentation.Features.UserRoles.Utilities;

namespace InstaConnect.Identity.Presentation.Features.UserRoles.Models.Requests;

public record GetAllUserRolesApiRequest(
	[FromRoute] string Id,
	[UserIdFromClaim] string CurrentId,
	[FromQuery] CommonSortOrder SortOrder = CommonDefaultValues.SortOrder,
	[FromQuery] UserRolesSortTerm SortTerm = UserRoleDefaultValues.SortTerm,
	[FromQuery] int Page = UserRoleDefaultValues.Page,
	[FromQuery] int PageSize = UserRoleDefaultValues.PageSize) : ISortableApiRequest<UserRolesSortTerm>, IPaginatableApiRequest, ICurrentUserableApiRequest;
