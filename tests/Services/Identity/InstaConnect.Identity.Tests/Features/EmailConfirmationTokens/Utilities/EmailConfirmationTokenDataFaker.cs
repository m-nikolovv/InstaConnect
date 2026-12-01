namespace InstaConnect.Identity.Tests.Features.EmailConfirmationTokens.Utilities;

public static class EmailConfirmationTokenDataFaker
{
	public static string GetValue()
	{
		return DataFaker.GetAverageString(EmailConfirmationTokenConfigurations.ValueMaxLength, EmailConfirmationTokenConfigurations.ValueMinLength);
	}

	public static DateTimeOffset GetCreatedAtUtc()
	{
		return DataFaker.GetSoonDate();
	}

	public static DateTimeOffset GetExpiresAtUtc()
	{
		return DataFaker.GetSoonDate();
	}

	public static int GetLifetimeSeconds()
	{
		return DataFaker.GetRandomNumber();
	}

	public static DateTimeOffset GetExpired(DateTimeOffset expiresAtUtc)
	{
		return DataFaker.GetFutureDate(expiresAtUtc);
	}

	public static DateTimeOffset GetUnexpired(DateTimeOffset expiresAtUtc)
	{
		return DataFaker.GetPastDate(expiresAtUtc);
	}

	public static int GetEmailConfirmationTokensCount()
	{
		const int Count = 3;

		return Count;
	}
}
