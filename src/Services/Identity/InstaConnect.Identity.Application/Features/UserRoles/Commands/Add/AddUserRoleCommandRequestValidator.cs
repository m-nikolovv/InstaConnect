namespace InstaConnect.Identity.Application.Features.UserRoles.Commands.Add;

public class AddUserRoleCommandRequestValidator : AbstractValidator<AddUserRoleCommandRequest>
{
	public AddUserRoleCommandRequestValidator()
	{
		RuleFor(r => r.Id)
			.NotEmptyWithMessage()
			.UserIdMinLengthWithMessage()
			.UserIdMaxLengthWithMessage();

		RuleFor(r => r.Role)
			.NotEmptyWithMessage();
	}
}
