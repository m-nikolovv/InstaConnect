using InstaConnect.Identity.Presentation.Features.EmailConfirmationTokens.Controllers.v1;

namespace InstaConnect.Identity.Presentation.Tests.Features.EmailConfirmationTokens.Utilities;

public static class EmailConfirmationTokenSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public EmailConfirmationTokenCommandController GetEmailConfirmationTokenCommandController()
		{
			return serviceProvider.GetRequiredService<EmailConfirmationTokenCommandController>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public EmailConfirmationTokenCommandController GetEmailConfirmationTokenCommandController()
		{
			return serviceScope.ServiceProvider.GetEmailConfirmationTokenCommandController();
		}
	}
}
