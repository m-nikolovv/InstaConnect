using InstaConnect.Identity.Application.Features.RefreshTokens.Extensions;

namespace InstaConnect.Identity.Application.Features.RefreshTokens.Commands.Delete;

public class DeleteRefreshTokenCommandRequestValidator : AbstractValidator<DeleteRefreshTokenCommandRequest>
{
	public DeleteRefreshTokenCommandRequestValidator()
	{
		RuleFor(r => r.Id)
			.NotEmptyWithMessage()
			.UserIdMinLengthWithMessage()
			.UserIdMaxLengthWithMessage();

		RuleFor(r => r.Value)
			.NotEmptyWithMessage()
			.RefreshTokenValueMinLengthWithMessage()
			.RefreshTokenValueMaxLengthWithMessage();
	}
}
