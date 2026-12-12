namespace InstaConnect.Identity.Application.Features.UserRoles.Commands.Delete;

public class DeleteUserRoleCommandRequestValidator : AbstractValidator<DeleteUserRoleCommandRequest>
{
	public DeleteUserRoleCommandRequestValidator()
	{
		RuleFor(r => r.Id)
			.NotEmptyWithMessage()
			.UserIdMinLengthWithMessage()
			.UserIdMaxLengthWithMessage();

		RuleFor(r => r.Role)
			.NotEmptyWithMessage();
	}
}
