using Microsoft.Extensions.Hosting;

namespace InstaConnect.Common.Presentation.Features.Common.Extensions;

public static class HostBuilderExtensions
{
	extension(IHostBuilder hostBuilder)
	{
		public IHostBuilder UseServiceProviders()
		{
			hostBuilder.UseDefaultServiceProvider(options => options.ValidateOnBuild = false);

			return hostBuilder;
		}
	}
}
