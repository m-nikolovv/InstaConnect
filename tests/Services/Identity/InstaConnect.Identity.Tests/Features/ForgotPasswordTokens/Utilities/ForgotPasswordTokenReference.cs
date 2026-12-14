namespace InstaConnect.Identity.Tests.Features.ForgotPasswordTokens.Utilities;

public static class ForgotPasswordTokenReference
{
	extension(ICollection<ForgotPasswordToken> forgotPasswordTokens)
	{
		public ICollection<ForgotPasswordToken> SetUser()
		{
			foreach (var forgotPasswordToken in forgotPasswordTokens)
			{
				forgotPasswordToken.SetUser();
			}

			return forgotPasswordTokens;
		}

		public ForgotPasswordToken FirstNot(ForgotPasswordToken forgotPasswordToken)
		{
			return forgotPasswordTokens.First(f => f.Id != forgotPasswordToken.Id);
		}

		public ForgotPasswordToken FirstByNotUser(User user)
		{
			return forgotPasswordTokens.First(f => f.Id.Id != user.Id);
		}
	}

	extension(ForgotPasswordToken? forgotPasswordToken)
	{
		public ForgotPasswordToken? SetUser()
		{
			forgotPasswordToken?.User?.AddForgotPasswordToken(forgotPasswordToken);

			return forgotPasswordToken;
		}
	}
}
