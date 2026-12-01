using InstaConnect.Common.Presentation.Features.AccessTokens.Extensions;
using InstaConnect.Common.Presentation.Features.Controllers.Extensions;
using InstaConnect.Common.Presentation.Features.Databases.Extensions;
using InstaConnect.Common.Presentation.Features.Exceptions.Extensions;
using InstaConnect.Identity.Presentation.Features.UserClaims.Extensions;
using InstaConnect.Identity.Presentation.Features.Users.Extensions;

namespace InstaConnect.Identity.Presentation.Features.Common.Extensions;

public static class WebApplicationExtensions
{
	extension(WebApplication application)
	{
		public WebApplication UsePresentation()
		{
			return application
				.UseForwardedHeaderPolicies()
				.UseExceptions()
				.UseCorsPolicies()
				.UseAccessTokens()
				.UseRateLimiterPolicies()
				.MapApiControllers()
				.MapHealthCheckEndpoints()
				.MapUserHub()
				.MapUserClaimHub();
		}

		public async Task RunPresentationAsync(CancellationToken cancellationToken)
		{
			await application.UseDatabaseInitializerAsync(cancellationToken);

			await application.StartAsync(cancellationToken);

			await application.UseDatabaseSeederAsync(cancellationToken);

			await application.WaitForShutdownAsync(cancellationToken);
		}
	}
}
