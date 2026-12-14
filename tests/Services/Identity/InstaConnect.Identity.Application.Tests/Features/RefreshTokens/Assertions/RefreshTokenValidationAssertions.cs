namespace InstaConnect.Identity.Application.Tests.Features.RefreshTokens.Assertions;

public static class RefreshTokenValidationAssertions
{
	extension(TestValidationResult<DeleteRefreshTokenCommandRequest> response)
	{
		public void ShouldHaveValidationErrorForId(
			DeleteRefreshTokenCommandRequest request,
			IStringMessageTransformer messageTransformer)
		{
			response.ShouldHaveValidationErrorForProperty(request, p => p.Id, messageTransformer);
		}

		public void ShouldHaveValidationErrorForValue(
			DeleteRefreshTokenCommandRequest request,
			IStringMessageTransformer messageTransformer)
		{
			response.ShouldHaveValidationErrorForProperty(request, p => p.Value, messageTransformer);
		}
	}

	extension(TestValidationResult<IssueRefreshTokenCommandRequest> response)
	{
		public void ShouldHaveValidationErrorForName(
			IssueRefreshTokenCommandRequest request,
			IStringMessageTransformer messageTransformer)
		{
			response.ShouldHaveValidationErrorForProperty(request, p => p.Name, messageTransformer);
		}

		public void ShouldHaveValidationErrorForPassword(
			IssueRefreshTokenCommandRequest request,
			IStringMessageTransformer messageTransformer)
		{
			response.ShouldHaveValidationErrorForProperty(request, p => p.Password, messageTransformer);
		}
	}

	extension(TestValidationResult<RotateRefreshTokenCommandRequest> response)
	{
		public void ShouldHaveValidationErrorForId(
			RotateRefreshTokenCommandRequest request,
			IStringMessageTransformer messageTransformer)
		{
			response.ShouldHaveValidationErrorForProperty(request, p => p.Id, messageTransformer);
		}

		public void ShouldHaveValidationErrorForValue(
			RotateRefreshTokenCommandRequest request,
			IStringMessageTransformer messageTransformer)
		{
			response.ShouldHaveValidationErrorForProperty(request, p => p.Value, messageTransformer);
		}
	}
}
