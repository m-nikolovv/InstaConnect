using InstaConnect.Identity.Application.Features.UserRoles.Extensions;

namespace InstaConnect.Identity.Application.Features.UserRoles.Queries.GetAll;

public class GetAllUserRolesQueryRequestValidator : AbstractValidator<GetAllUserRolesQueryRequest>
{
	public GetAllUserRolesQueryRequestValidator()
	{
		RuleFor(c => c.Id)
			.NotEmptyWithMessage()
			.UserIdMinLengthWithMessage()
			.UserIdMaxLengthWithMessage();

		RuleFor(c => c.CurrentId)
			.UserIdMaxLengthWithMessage();

		RuleFor(q => q.SortOrder)
			.NotEmptyWithMessage();

		RuleFor(q => q.SortTerm)
			.NotEmptyWithMessage();

		RuleFor(q => q.Page)
			.UserRolePageMinValueWithMessage()
			.UserRolePageMaxValueWithMessage();

		RuleFor(q => q.PageSize)
			.UserRolePageSizeMinValueWithMessage()
			.UserRolePageSizeMaxValueWithMessage();
	}
}
