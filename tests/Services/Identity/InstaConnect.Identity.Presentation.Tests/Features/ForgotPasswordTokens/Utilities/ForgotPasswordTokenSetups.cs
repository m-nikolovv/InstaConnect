using InstaConnect.Identity.Presentation.Features.ForgotPasswordTokens.Controllers.v1;

namespace InstaConnect.Identity.Presentation.Tests.Features.ForgotPasswordTokens.Utilities;

public static class ForgotPasswordTokenSetups
{
	extension(IServiceProvider serviceProvider)
	{
		public ForgotPasswordTokenCommandController GetForgotPasswordTokenCommandController()
		{
			return serviceProvider.GetRequiredService<ForgotPasswordTokenCommandController>();
		}
	}

	extension(IServiceScope serviceScope)
	{
		public ForgotPasswordTokenCommandController GetForgotPasswordTokenCommandController()
		{
			return serviceScope.ServiceProvider.GetForgotPasswordTokenCommandController();
		}
	}
}
