namespace InstaConnect.Identity.Tests.Features.EmailConfirmationTokens.Utilities;

public static class EmailConfirmationTokenReference
{
	extension(ICollection<EmailConfirmationToken> emailConfirmationTokens)
	{
		public ICollection<EmailConfirmationToken> SetUser()
		{
			foreach (var emailConfirmationToken in emailConfirmationTokens)
			{
				emailConfirmationToken.SetUser();
			}

			return emailConfirmationTokens;
		}

		public EmailConfirmationToken FirstNot(EmailConfirmationToken emailConfirmationToken)
		{
			return emailConfirmationTokens.First(e => e.Id != emailConfirmationToken.Id);
		}

		public EmailConfirmationToken FirstByNotUser(User user)
		{
			return emailConfirmationTokens.First(e => e.Id.Id != user.Id);
		}
	}

	extension(EmailConfirmationToken? emailConfirmationToken)
	{
		public EmailConfirmationToken? SetUser()
		{
			emailConfirmationToken?.User?.AddEmailConfirmationToken(emailConfirmationToken);

			return emailConfirmationToken;
		}
	}
}
